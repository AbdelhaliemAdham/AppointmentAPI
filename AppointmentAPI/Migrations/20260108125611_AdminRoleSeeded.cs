using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppointmentAPI.Migrations
{
    /// <inheritdoc />
    public partial class AdminRoleSeeded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Name", "Password", "Role" },
                values: new object[] { new Guid("6ff43d99-dd6c-4475-965d-b70688375214"), "admin@test.com", "Admin User", "$2a$11$D8gMlkv0WizNIiWqG4d5xOu2HNj2jp/mROur1W2wn22ux6qL/5Mk6", "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("6ff43d99-dd6c-4475-965d-b70688375214"));
        }
    }
}
