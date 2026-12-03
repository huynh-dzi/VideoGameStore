using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VideoGameStore.Migrations
{
    /// <inheritdoc />
    public partial class updateplatformname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Platforms",
                keyColumn: "PlatformId",
                keyValue: 3,
                column: "Name",
                value: "Nintendo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Platforms",
                keyColumn: "PlatformId",
                keyValue: 3,
                column: "Name",
                value: "Nintendo Switch");
        }
    }
}
