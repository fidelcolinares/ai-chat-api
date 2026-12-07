using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.ML.Tokenizers;
using MiniBot.Api.Data;
using MiniBot.Api.DTOs;
using MiniBot.Api.Enums;
using MiniBot.Api.Models;
using OpenAI;
using System.ClientModel;

namespace MiniBot.Api.Services
{
    public class Response
    {
        public int ConversationId { get; set; }
        public string AssistantReply { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ChatException : Exception
    {
        public int StatusCode { get; }

        public ChatException(string message, int statusCode = 400)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public class ChatService
    {

        private readonly ApplicationDbContext _context;

        public ChatService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Response> GetResponseAsync(MessageDto dto, int userId)
        {
            const decimal InputPricePerMillionTokens = 2; // $2 per 1,000,000 input tokens
            const decimal OutputPricePerMillionTokens = 10; // $10 per 1,000,000 output tokens

            var userUsage = await _context.UserUsages
                .Include(u => u.Plan)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (userUsage?.Plan == null)
                throw new ChatException(
                    "You don't have an active plan. Please subscribe to continue.");

            //var conversationExists = await _context.Conversations
            //    .AnyAsync(c => c.Id == dto.ConversationId && c.UserId == userId);
            int conversationId;

            if (dto.ConversationId == null || dto.ConversationId == 0)
            {
                var newConversation = new Conversation
                {
                    Title = dto.Content,
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow
                };

                await _context.Conversations.AddAsync(newConversation);
                await _context.SaveChangesAsync();

                conversationId = newConversation.Id;
            }
            else
            {
                conversationId = dto.ConversationId.Value;
            }

            var plan = userUsage.Plan;

            var now = DateTime.UtcNow;
            var minuteAgo = now.AddSeconds(-60);
            var dayStart = now.Date;
            var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0,
                DateTimeKind.Utc);

            // 1. Check requests in the rolling 60-second window.
            var requestsLastMinute = await _context.UsageRecords
                .CountAsync(r =>
                    r.UserId == userId &&
                    r.CreatedAt > minuteAgo &&
                    r.CreatedAt <= now);

            if (requestsLastMinute >= plan.MaxRequestsPerMinute)
                throw new ChatException(
                    "Rate limit reached. Please try again later.", 429);

            var endpoint = new Uri("https://openrouter.ai/api/v1");

            var config = new ConfigurationBuilder()
                .AddUserSecrets<Program>()
                .Build();

            const string modelName = "gpt-4o";

            string model = config["ModelName"] ?? modelName;
            string key = config["OpenAIKey"]
                ?? throw new InvalidOperationException("OpenAIKey is missing.");

            var options = new OpenAIClientOptions
            {
                Endpoint = endpoint
            };

            IChatClient chatClient = new OpenAIClient(
                new ApiKeyCredential(key),
                options)
            .GetChatClient(model)
            .AsIChatClient();

            var tokenizer = TiktokenTokenizer.CreateForModel(modelName);

            List<ChatMessage> history =
            [
                new ChatMessage(ChatRole.System, """
                    You are a helpful AI assistant. Answer questions clearly,
                    accurately, and concisely. Explain complex topics simply,
                    provide examples when useful, and admit when you are unsure.
                    """)
            ];

            // 2. Retrieve previous messages
            var previousMessages = await _context.Messages
                .Where(m => m.ConversationId == dto.ConversationId)
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.Id)
                .ToListAsync();

            // 3. Add previous messages to the history
            foreach (var message in previousMessages)
            {
                var role = message.Role switch
                {
                    MessageRole.User => ChatRole.User,
                    MessageRole.Assistant => ChatRole.Assistant,
                    MessageRole.System => ChatRole.System,
                    _ => throw new InvalidOperationException(
                        $"Unsupported message role: {message.Role}")
                };

                history.Add(new ChatMessage(role, message.Content));
            }

            // 4. Add the new user message
            List<ChatMessage> messagesToSend = [.. history];
            messagesToSend.Add(new ChatMessage(ChatRole.User, dto.Content));

            // 5. Count tokens for the entire prompt, including conversation history.
            int inputTokens = messagesToSend.Sum(m =>
                tokenizer.CountTokens(m.Text ?? string.Empty));

            // 6. Check daily token usage.
            long dailyTokensUsed = await _context.UsageRecords
                .Where(r => r.UserId == userId &&
                            r.CreatedAt >= dayStart &&
                            r.CreatedAt <= now)
                .SumAsync(r => (long?)r.TotalTokens) ?? 0L;

            if (dailyTokensUsed + inputTokens > plan.DailyTokenLimit)
                throw new ChatException(
                    "Daily token limit reached. Upgrade your plan or try again tomorrow.", 429);

            // 7. Check monthly token usage.
            long monthlyTokensUsed = await _context.UsageRecords
                .Where(r => r.UserId == userId &&
                            r.CreatedAt >= monthStart &&
                            r.CreatedAt <= now)
                .SumAsync(r => (long?)r.TotalTokens) ?? 0L;

            if (monthlyTokensUsed + inputTokens > plan.MonthlyTokenLimit)
                throw new ChatException(
                   "Monthly token limit reached. Upgrade your plan or try again next month.", 429);
           
            // 8. Only call the AI after the checks pass.
            var response = await chatClient.GetResponseAsync(
                messagesToSend,
                new ChatOptions
                {
                    MaxOutputTokens = plan.MaxOutputTokens
                });

            string assistantReply = response.Text;
            int outputTokens = tokenizer.CountTokens(assistantReply);
            long totalTokens = (long)inputTokens + outputTokens;

            userUsage.InputTokensUsed += inputTokens;
            userUsage.OutputTokensUsed += outputTokens;
            userUsage.RequestsUsed += 1;

            var userMessage = new Message
            {
                ConversationId = conversationId,
                Role = MessageRole.User,
                Content = dto.Content,
                InputTokens = inputTokens
            };

            _context.Messages.Add(userMessage);

            var assistantMessage = new Message
            {
                ConversationId = conversationId,
                Role = MessageRole.Assistant,
                Content = assistantReply,
                OutputTokens = outputTokens
            };

            _context.Messages.Add(assistantMessage);

            // Save both messages first to generate their IDs
            await _context.SaveChangesAsync();

            decimal inputCost = (inputTokens * InputPricePerMillionTokens) / 1000000m;
            decimal outputCost = (outputTokens * OutputPricePerMillionTokens) / 1000000m;
            decimal totalCost = inputCost + outputCost;

            var usageRecord = new UsageRecord
            {
                UserId = userId,
                MessageId = assistantMessage.Id,
                ModelName = ModelName.NvidiaNemotron35LightningFree,
                InputTokens = inputTokens,
                OutputTokens = outputTokens,
                TotalTokens = (int)totalTokens,
                EstimatedCost = totalCost, // Placeholder for cost calculation
                Status = Status.Success
            };

            _context.UsageRecords.Add(usageRecord);

            await _context.SaveChangesAsync();

            return new Response
            {
                ConversationId = conversationId,
                AssistantReply = assistantReply,
                CreatedAt = DateTime.UtcNow
            };

        }
    }
}