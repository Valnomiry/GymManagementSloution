using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GymManagement.Migrations
{
    /// <inheritdoc />
    public partial class removeolddatasedding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Plans",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Plans",
                columns: new[] { "Id", "CreatedAt", "Description", "DurationDays", "IsActive", "MemberId", "Name", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 19, 21, 50, 54, 0, DateTimeKind.Utc), "Manage your gym membership packages", 30, true, null, "Basic Plan", 300.00m, null },
                    { 2, new DateTime(2026, 5, 19, 21, 50, 54, 0, DateTimeKind.Utc), "Manage your gym membership packages", 30, true, null, "Standard Plan", 400.00m, null },
                    { 3, new DateTime(2026, 5, 19, 21, 50, 54, 0, DateTimeKind.Utc), "Manage your gym membership packages", 30, false, null, "Premium Plan", 500.00m, null }
                });
        }
    }
}
