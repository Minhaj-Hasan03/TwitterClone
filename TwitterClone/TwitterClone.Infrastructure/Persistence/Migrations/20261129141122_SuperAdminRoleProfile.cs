using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SuperAdminRoleProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 14, 11, 22, 12, DateTimeKind.Utc).AddTicks(4845));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d2d58110-2690-460c-9f11-05633234ea37"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 14, 11, 22, 12, DateTimeKind.Utc).AddTicks(4847));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 29, 14, 11, 22, 12, DateTimeKind.Utc).AddTicks(4841));

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("1456c640-c19c-463c-9051-1d6f4b0e3b8f"), new DateTime(2026, 11, 29, 14, 11, 22, 13, DateTimeKind.Utc).AddTicks(1677), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") },
                    { new Guid("629bae52-1d74-4a3d-95c5-d718bf3f3057"), new DateTime(2026, 11, 29, 14, 11, 22, 13, DateTimeKind.Utc).AddTicks(1681), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"), new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e") },
                    { new Guid("78bbac24-78e1-4352-bdca-beb69dd357f1"), new DateTime(2026, 11, 29, 14, 11, 22, 13, DateTimeKind.Utc).AddTicks(1691), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ab069366-28e0-485a-81ca-9c1bc439ec10"), new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e") },
                    { new Guid("9d716473-0555-4615-b01b-416969792492"), new DateTime(2026, 11, 29, 14, 11, 22, 13, DateTimeKind.Utc).AddTicks(1671), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("ed986696-6f4a-49a6-a4da-cd072c4a3020"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") },
                    { new Guid("d05b7097-e112-4f50-a4a5-906bdbf741d2"), new DateTime(2026, 11, 29, 14, 11, 22, 13, DateTimeKind.Utc).AddTicks(1679), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("d2d58110-2690-460c-9f11-05633234ea37"), new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745") }
                });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("35c51d71-265b-4d16-8bf2-0133c505769c"),
                columns: new[] { "CreatedAt", "ModifiedBy" },
                values: new object[] { new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e"),
                columns: new[] { "CreatedAt", "ModifiedBy" },
                values: new object[] { new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745"),
                columns: new[] { "CreatedAt", "ModifiedBy" },
                values: new object[] { new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000") });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "Name" },
                values: new object[] { new Guid("22c8c690-18c4-4a00-8377-a244cfb105a2"), new DateTime(2026, 11, 29, 14, 11, 22, 12, DateTimeKind.Utc).AddTicks(6555), new Guid("00000000-0000-0000-0000-000000000000"), null, new Guid("00000000-0000-0000-0000-000000000000"), "SuperAdmin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1456c640-c19c-463c-9051-1d6f4b0e3b8f"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("629bae52-1d74-4a3d-95c5-d718bf3f3057"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("78bbac24-78e1-4352-bdca-beb69dd357f1"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9d716473-0555-4615-b01b-416969792492"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("d05b7097-e112-4f50-a4a5-906bdbf741d2"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22c8c690-18c4-4a00-8377-a244cfb105a2"));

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
                columns: new[] { "CreatedAt", "ModifiedBy" },
                values: new object[] { new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(4676), null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("7a7513f6-60f0-4f86-bd59-c42c8146181e"),
                columns: new[] { "CreatedAt", "ModifiedBy" },
                values: new object[] { new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(4674), null });

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b1ca7713-bc3c-4eb1-bf3b-d97cbcb6c745"),
                columns: new[] { "CreatedAt", "ModifiedBy" },
                values: new object[] { new DateTime(2026, 11, 29, 13, 46, 48, 485, DateTimeKind.Utc).AddTicks(4671), null });
        }
    }
}
