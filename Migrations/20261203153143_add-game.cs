using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VideoGameStore.Migrations
{
    /// <inheritdoc />
    public partial class addgame : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "Id", "Description", "PlatformId", "Price", "Title", "YearReleased" },
                values: new object[,]
                {
                    { 4, "A chaotic kart racer game with expanded tracks and vehicles", 3, 79.99m, "Mario Kart World", 2025 },
                    { 5, "A platformer game about Donkey Kong recovering stolen bananas", 3, 69.99m, "Donkey Kong Bananza", 2021 },
                    { 6, "An open-world game about crime set in the state of Leonida of Vice City", 1, 99.99m, "Grand Theft Auto VI", 2026 },
                    { 7, "A western-themed action-adventure game", 1, 59.99m, "Red Dead Redemption 2", 2018 },
                    { 8, "A tactical military first-person shooter game", 2, 69.99m, "Call of Duty: Modern Warfare 4", 2026 },
                    { 9, "A sandbox game about building and exploring virtual worlds", 2, 19.99m, "Minecraft", 2011 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "Id",
                keyValue: 9);
        }
    }
}
