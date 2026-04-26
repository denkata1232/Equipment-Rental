using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Equipment_Rental.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdminFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEFpzDUUIcdNeMt9HTOdlxDCYCZwGbI8/VzqEvDjvumIlKQD3su2jZT43em2o9Fn4zw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEN9oGkydBTWKg8KH3e0KGBaMOQpYENczlnJWpEH/RmbPXlO8fTy3W1l39hjWuepQoA==");
        }
    }
}
