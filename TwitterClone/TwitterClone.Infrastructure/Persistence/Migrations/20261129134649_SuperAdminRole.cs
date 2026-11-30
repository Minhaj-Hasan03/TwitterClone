using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SuperAdminRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("55eb7f4a-156c-4de7-a9d4-39fdb6be6556"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("712fe51f-db7e-4fe4-9d75-34c6cad6b368"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("8ad2930c-9e9e-4117-8c01-c0cccd1f9988"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dea7efbd-0f1f-4204-b8bd-26480df4c967"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("f4fbf05a-21ce-41fa-bece-6baaa1110152"));

            migrationBuilder.AddColumn<string>(
                name: "AvatarUrl",
                table: "Users",
                type: "character varying(280)",
                maxLength: 280,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "Users",
                type: "character varying(160)",
                maxLength: 160,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Users",
                type: "character varying(15)",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(3034));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d2d58110-2690-460c-9f11-05633234ea37"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(3036));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(3030));

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("23715025-f2ca-42ac-91ae-ad30ca25af14"), new DateTime(2026, 11, 29, 13, 46, 48, 486, DateTimeKind.Utc).AddTicks(320), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("d2d58110-2690-460c-9f11-05633234ea37"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") },
                    { new Guid("3fa72574-f12d-4cca-8d39-843d8cf3dffb"), new DateTime(2026, 11, 29, 13, 46, 48, 486, DateTimeKind.Utc).AddTicks(313), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") },
                    { new Guid("99824622-507f-4d80-be52-d96ccd654d5e"), new DateTime(2026, 11, 29, 13, 46, 48, 486, DateTimeKind.Utc).AddTicks(322), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"), new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e") },
                    { new Guid("b7b52f07-790d-4324-bd85-1be370dbf0a6"), new DateTime(2026, 11, 29, 13, 46, 48, 486, DateTimeKind.Utc).AddTicks(324), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"), new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e") },
                    { new Guid("dcb80d1c-07fb-4e43-8016-6fa1f60b10b3"), new DateTime(2026, 11, 29, 13, 46, 48, 486, DateTimeKind.Utc).AddTicks(319), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("35c51d71-265b-4d16-8bf2-0133c505769c"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(4676));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(4674));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(4671));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("23715025-f2ca-42ac-91ae-ad30ca25af14"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3fa72574-f12d-4cca-8d39-843d8cf3dffb"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("99824622-507f-4d80-be52-d96ccd654d5e"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("b7b52f07-790d-4324-bd85-1be370dbf0a6"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dcb80d1c-07fb-4e43-8016-6fa1f60b10b3"));

            migrationBuilder.DropColumn(
                name: "AvatarUrl",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Bio",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(1457));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d2d58110-2690-460c-9f11-05633234ea37"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(1459));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(1454));

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("55eb7f4a-156c-4de7-a9d4-39fdb6be6556"), new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(7962), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("d2d58110-2690-460c-9f11-05633234ea37"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") },
                    { new Guid("712fe51f-db7e-4fe4-9d75-34c6cad6b368"), new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(7954), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") },
                    { new Guid("8ad2930c-9e9e-4117-8c01-c0cccd1f9988"), new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(7960), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") },
                    { new Guid("dea7efbd-0f1f-4204-b8bd-26480df4c967"), new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(7974), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"), new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e") },
                    { new Guid("f4fbf05a-21ce-41fa-bece-6baaa1110152"), new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(7964), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"), new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e") }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("35c51d71-265b-4d16-8bf2-0133c505769c"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(3003));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(3002));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 25, 15, 44, 35, 505, DateTimeKind.Utc).AddTicks(2998));
        }
    }
}
