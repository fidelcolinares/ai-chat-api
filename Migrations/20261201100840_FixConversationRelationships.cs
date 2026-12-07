using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBot.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixConversationRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_conversations_users_user_id1",
                table: "conversations");

            migrationBuilder.DropIndex(
                name: "ix_conversations_user_id1",
                table: "conversations");

            migrationBuilder.DropColumn(
                name: "user_id1",
                table: "conversations");

            migrationBuilder.AddColumn<int>(
                name: "message_id1",
                table: "usage_records",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_usage_records_message_id1",
                table: "usage_records",
                column: "message_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_usage_records_messages_message_id1",
                table: "usage_records",
                column: "message_id1",
                principalTable: "messages",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_usage_records_messages_message_id1",
                table: "usage_records");

            migrationBuilder.DropIndex(
                name: "ix_usage_records_message_id1",
                table: "usage_records");

            migrationBuilder.DropColumn(
                name: "message_id1",
                table: "usage_records");

            migrationBuilder.AddColumn<int>(
                name: "user_id1",
                table: "conversations",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_conversations_user_id1",
                table: "conversations",
                column: "user_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_conversations_users_user_id1",
                table: "conversations",
                column: "user_id1",
                principalTable: "users",
                principalColumn: "id");
        }
    }
}
