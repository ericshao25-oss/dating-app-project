using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPersonalSite.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceIsActiveWithMatchStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_active",
                table: "matches");

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "matches",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "status",
                table: "matches");

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "matches",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
