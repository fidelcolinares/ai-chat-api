
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MiniBot.Api.Models;

namespace MiniBot.Api.Data
{
        public class ApplicationDbContext : DbContext
        {
            
            public DbSet<User> Users { set; get; }
            public DbSet<Conversation> Conversations { set; get; }
            public DbSet<Message> Messages { set; get; }
            public DbSet<Plan> Plans { set; get; }
            public DbSet<UserUsage> UserUsages { set; get; }
            public DbSet<UsageRecord> UsageRecords { set; get; }
            public DbSet<RefreshToken> RefreshTokens { set; get; }


        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
                : base(options) { }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<User>(entity =>
                {
                    entity.HasKey(u => u.Id);

                    entity.Property(u => u.Username)
                        .HasMaxLength(70)
                        .IsRequired();

                    entity.Property(u => u.Email)
                        .HasMaxLength(70)
                        .IsRequired();

                    entity.HasIndex(u => u.Email)
                        .IsUnique();

                    entity.Property(u => u.Password)
                        .HasMaxLength(255)
                        .IsRequired();
                });

                modelBuilder.Entity<Conversation>(entity =>
                {
                    entity.HasKey(c => c.Id);

                    entity.Property(c => c.Title)
                        .HasMaxLength(200);

                    entity.HasOne(c => c.User)
                        .WithMany()
                        .HasForeignKey(c => c.UserId)
                        .OnDelete(DeleteBehavior.Cascade);

                    entity.HasMany(c => c.Messages)
                        .WithOne(m => m.Conversation)
                        .HasForeignKey(m => m.ConversationId)
                        .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<Message>(entity =>
                {
                    entity.HasKey(m => m.Id);

                    entity.Property(m => m.Role)
                        .HasMaxLength(1)
                        .IsRequired();

                    entity.Property(m => m.Content)
                        .IsRequired();

                    entity.HasOne(m => m.Conversation)
                        .WithMany(c => c.Messages)
                        .HasForeignKey(m => m.ConversationId)
                        .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<Plan>(entity =>
                    {
                        entity.HasKey(p => p.Id);
                        entity.Property(p => p.Name)
                            .IsRequired();
                        entity.HasIndex(p => p.Name)
                            .IsUnique();
                        entity.Property(p => p.DailyTokenLimit)
                            .IsRequired();
                        entity.Property(p => p.MonthlyTokenLimit)
                            .IsRequired();
                        entity.Property(p => p.MaxRequestsPerMinute)
                            .IsRequired();
                        entity.Property(p => p.MaxOutputTokens)
                            .IsRequired();
                    });

                modelBuilder.Entity<UserUsage>(entity =>
                {
                    entity.HasKey(u => u.Id);

                    entity.Property(u => u.PeriodStart)
                        .IsRequired();

                    entity.Property(u => u.InputTokensUsed)
                        .HasDefaultValue(0L);

                    entity.Property(u => u.OutputTokensUsed)
                        .HasDefaultValue(0L);

                    entity.Property(u => u.RequestsUsed)
                        .HasDefaultValue(0);

                    entity.HasOne(u => u.User)
                        .WithMany()
                        .HasForeignKey(u => u.UserId)
                        .OnDelete(DeleteBehavior.Cascade);

                    entity.HasOne(u => u.Plan)
                        .WithMany()
                        .HasForeignKey(u => u.PlanId)
                        .OnDelete(DeleteBehavior.Cascade);
                });

                modelBuilder.Entity<UsageRecord>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.ModelName)
                    .HasConversion<string>()
                    .HasMaxLength(70);

                entity.Property(u => u.InputTokens).IsRequired();
                entity.Property(u => u.OutputTokens).IsRequired();
                entity.Property(u => u.TotalTokens).IsRequired();
                entity.Property(u => u.EstimatedCost).IsRequired();

                entity.Property(u => u.Status)
                    .HasConversion<string>()
                    .HasMaxLength(20)
                    .IsRequired();

                entity.HasOne(u => u.User)
                    .WithMany()
                    .HasForeignKey(u => u.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.Message)
                    .WithMany(m => m.UsageRecords)
                    .HasForeignKey(u => u.MessageId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

                modelBuilder.Entity<RefreshToken>(entity =>
                {
                    entity.HasKey(rt => rt.Id);
                    entity.Property(rt => rt.Token)
                        .IsRequired();
                    entity.Property(rt => rt.Expires)
                        .IsRequired();
                    entity.Property(rt => rt.Created)
                        .IsRequired();
                    entity.Property(rt => rt.IsRevoked)
                        .HasDefaultValue(false);
                    entity.HasOne(rt => rt.User)
                        .WithMany()
                        .HasForeignKey(rt => rt.UserId)
                        .OnDelete(DeleteBehavior.Cascade);
                });

        }

        }
}
