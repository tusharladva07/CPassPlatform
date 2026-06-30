using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantPaaSSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMessageLogsuserid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "MessageLogs",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MessageLogs");
        }
    }
}
