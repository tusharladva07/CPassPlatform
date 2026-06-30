using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantPaaSSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class updatemodelTenants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_applications_tenants_TenantId",
                table: "applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_tenants_TenantId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Providers_tenants_TenantId",
                table: "Providers");

            migrationBuilder.DropForeignKey(
                name: "FK_users_tenants_TenantId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "Plan",
                table: "tenants");

            migrationBuilder.RenameColumn(
                name: "Slug",
                table: "tenants",
                newName: "Domain");

            migrationBuilder.RenameIndex(
                name: "IX_tenants_Slug",
                table: "tenants",
                newName: "IX_tenants_Domain");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "tenants",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "tenants",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "tenants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_applications_tenants_TenantId",
                table: "applications",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_tenants_TenantId",
                table: "Messages",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Providers_tenants_TenantId",
                table: "Providers",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_users_tenants_TenantId",
                table: "users",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_applications_tenants_TenantId",
                table: "applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_tenants_TenantId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Providers_tenants_TenantId",
                table: "Providers");

            migrationBuilder.DropForeignKey(
                name: "FK_users_tenants_TenantId",
                table: "users");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "tenants");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "tenants");

            migrationBuilder.RenameColumn(
                name: "Domain",
                table: "tenants",
                newName: "Slug");

            migrationBuilder.RenameIndex(
                name: "IX_tenants_Domain",
                table: "tenants",
                newName: "IX_tenants_Slug");

            migrationBuilder.AddColumn<string>(
                name: "Plan",
                table: "tenants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_applications_tenants_TenantId",
                table: "applications",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_tenants_TenantId",
                table: "Messages",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Providers_tenants_TenantId",
                table: "Providers",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_users_tenants_TenantId",
                table: "users",
                column: "TenantId",
                principalTable: "tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
