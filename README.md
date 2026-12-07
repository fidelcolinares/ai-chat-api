# MiniBot API

## Description

MiniBot is a .NET 10 ASP.NET Core Web API for an AI chat application. It manages users, conversations, messages, subscriptions, and AI-generated responses through an OpenAI-compatible API.

## What I Learned

- How AI models process text as tokens using tokenization.
- How to count input and output tokens for each request.
- How to calculate estimated AI usage costs from token counts.
- How to use the `Microsoft.ML.Tokenizers` library and its `TiktokenTokenizer` implementation for token counting.
- How to enforce daily, monthly, and per-minute usage limits.
- How to store AI usage records together with conversation messages.
- How to integrate an OpenAI-compatible provider with `Microsoft.Extensions.AI`.
- How to protect API endpoints with JWT authentication and refresh tokens.

## Features

- User registration and password hashing
- JWT access tokens and refresh tokens
- Conversation and message management
- AI chat responses with conversation history
- Automatic conversation creation
- Daily and monthly token limits
- Requests-per-minute rate limiting
- AI token usage and estimated cost tracking
- PostgreSQL persistence with Entity Framework Core
- OpenAPI and Scalar documentation in Development mode

The tokenization packages used by the project are `Microsoft.ML.Tokenizers` and `Microsoft.ML.Tokenizers.Data.O200kBase`.

## Configuration

The project uses .NET User Secrets for local credentials. Configure the database, AI provider key, and optional model name:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=minibot;Username=postgres;Password=your-password"
dotnet user-secrets set "OpenAIKey" "your-openrouter-api-key"
dotnet user-secrets set "ModelName" "your-model-name"
```

`ModelName` is optional and defaults to `gpt-4o`. The current OpenAI-compatible endpoint is `https://openrouter.ai/api/v1`.

Subscriptions are for demonstration purposes only. The API assigns a selected plan and applies its usage limits, but it does not process payments or include real money purchases.

JWT settings are stored in `appsettings.json`. Replace the development JWT key before deploying:

```json
{
  "Jwt": {
	"Issuer": "MiniBot",
	"Audience": "MiniBotUsers",
	"ExpiresInMinutes": 15,
	"Key": "replace-with-a-long-random-secret"
  }
}
```

Apply the existing database migrations and run the API with:

```powershell
dotnet ef database update
dotnet run
```

## API Endpoints

All routes use the `/api` prefix. Protected endpoints require:

```text
Authorization: Bearer <access-token>
```

### Users

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| `POST` | `/api/users/register` | Public | Register a user |
| `POST` | `/api/users/login` | Public | Log in and receive access and refresh tokens |
| `POST` | `/api/users/refresh` | Public | Get new tokens using a refresh token |
| `GET` | `/api/users/{id}` | Public | Get basic user information |
| `GET` | `/api/users/me` | Required | Get the current user |
| `POST` | `/api/users/subscribe` | Required | Assign or change the user's plan |

### Conversations and Messages

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| `GET` | `/api/conversations` | Required | List the user's conversations |
| `GET` | `/api/conversations/{id}` | Required | Get a conversation |
| `POST` | `/api/conversations` | Required | Create a conversation |
| `GET` | `/api/conversations/{conversationId}/messages` | Required | List conversation messages |
| `GET` | `/api/messages` | Required | List the user's messages |
| `POST` | `/api/messages` | Required | Send a message and receive an AI response |

Example message request:

```json
{
  "conversationId": 1,
  "content": "Explain dependency injection in .NET."
}
```

Omit `conversationId` to create a new conversation automatically.

### Plans

| Method | Route | Auth | Description |
| --- | --- | --- | --- |
| `GET` | `/api/plans/{id}` | Required | Get a plan and its limits |
| `POST` | `/api/plans` | Required | Create a plan |

Available plan types are `Free`, `Basic`, and `Premium`.
