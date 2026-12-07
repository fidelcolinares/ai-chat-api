using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniBot.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixUsageRecordRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_usage_records_users_user_id1",
                table: "usage_records");

            migrationBuilder.DropForeignKey(
                name: "fk_user_usages_plans_plan_id1",
                table: "user_usages");

            migrationBuilder.DropForeignKey(
                name: "fk_user_usages_users_user_id1",
                table: "user_usages");

            migrationBuilder.DropIndex(
                name: "ix_user_usages_plan_id1",
                table: "user_usages");

            migrationBuilder.DropIndex(
                name: "ix_user_usages_user_id1",
                table: "user_usages");

            migrationBuilder.DropIndex(
                name: "ix_usage_records_user_id1",
                table: "usage_records");

            migrationBuilder.DropColumn(
                name: "plan_id1",
                table: "user_usages");

            migrationBuilder.DropColumn(
                name: "user_id1",
                table: "user_usages");

            migrationBuilder.DropColumn(
                name: "user_id1",
                table: "usage_records");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "plan_id1",
                table: "user_usages",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "user_id1",
                table: "user_usages",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "user_id1",
                table: "usage_records",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_usages_plan_id1",
                table: "user_usages",
                column: "plan_id1");

            migrationBuilder.CreateIndex(
                name: "ix_user_usages_user_id1",
                table: "user_usages",
                column: "user_id1");

            migrationBuilder.CreateIndex(
                name: "ix_usage_records_user_id1",
                table: "usage_records",
                column: "user_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_usage_records_users_user_id1",
                table: "usage_records",
                column: "user_id1",
                principalTable: "users",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_user_usages_plans_plan_id1",
                table: "user_usages",
                column: "plan_id1",
                principalTable: "plans",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_user_usages_users_user_id1",
                table: "user_usages",
                column: "user_id1",
                principalTable: "users",
                principalColumn: "id");
        }
    }
}
