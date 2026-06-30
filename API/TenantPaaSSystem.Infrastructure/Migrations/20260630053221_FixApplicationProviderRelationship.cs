using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantPaaSSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixApplicationProviderRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationProviders_Providers_ProviderId",
                table: "ApplicationProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationProviders_applications_ApplicationId",
                table: "ApplicationProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationProviders_applications_ApplicationsId",
                table: "ApplicationProviders");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationProviders_ApplicationId_Channel",
                table: "ApplicationProviders");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationProviders_ApplicationsId",
                table: "ApplicationProviders");

            migrationBuilder.DropColumn(
                name: "ApplicationsId",
                table: "ApplicationProviders");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationProviders_ApplicationId",
                table: "ApplicationProviders",
                column: "ApplicationId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationProviders_Providers_ProviderId",
                table: "ApplicationProviders",
                column: "ProviderId",
                principalTable: "Providers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationProviders_applications_ApplicationId",
                table: "ApplicationProviders",
                column: "ApplicationId",
                principalTable: "applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationProviders_Providers_ProviderId",
                table: "ApplicationProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationProviders_applications_ApplicationId",
                table: "ApplicationProviders");

            migrationBuilder.DropIndex(
                name: "IX_ApplicationProviders_ApplicationId",
                table: "ApplicationProviders");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationsId",
                table: "ApplicationProviders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationProviders_ApplicationId_Channel",
                table: "ApplicationProviders",
                columns: new[] { "ApplicationId", "Channel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationProviders_ApplicationsId",
                table: "ApplicationProviders",
                column: "ApplicationsId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationProviders_Providers_ProviderId",
                table: "ApplicationProviders",
                column: "ProviderId",
                principalTable: "Providers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationProviders_applications_ApplicationId",
                table: "ApplicationProviders",
                column: "ApplicationId",
                principalTable: "applications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationProviders_applications_ApplicationsId",
                table: "ApplicationProviders",
                column: "ApplicationsId",
                principalTable: "applications",
                principalColumn: "Id");
        }
    }
}
