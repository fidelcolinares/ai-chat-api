using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBot.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixMessageConversationRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No database changes needed.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "conversation_id1",
                table: "messages",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_messages_conversation_id1",
                table: "messages",
                column: "conversation_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_messages_conversations_conversation_id1",
                table: "messages",
                column: "conversation_id1",
                principalTable: "conversations",
                principalColumn: "id");
        }
    }
}
