using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyPersonalSite.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToMatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "matches",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_active",
                table: "matches");
        }
    }
}
