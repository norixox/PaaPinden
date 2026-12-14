using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PåPinden.Migrations
{
    /// <inheritdoc />
    public partial class AddPatternInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Difficulty",
                table: "Posts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NeedleSize",
                table: "Posts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Yarn",
                table: "Posts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Difficulty",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "NeedleSize",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "Yarn",
                table: "Posts");
        }
    }
}
