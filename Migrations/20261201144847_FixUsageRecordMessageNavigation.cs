using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBot.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixUsageRecordMessageNavigation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "message_id",
                table: "usage_records",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_usage_records_message_id",
                table: "usage_records",
                column: "message_id");

            migrationBuilder.AddForeignKey(
                name: "fk_usage_records_messages_message_id",
                table: "usage_records",
                column: "message_id",
                principalTable: "messages",
                principalColumn: "id");
        }
    }
}
