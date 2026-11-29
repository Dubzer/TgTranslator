using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TgTranslator.Migrations
{
    /// <inheritdoc />
    public partial class IgnoredLanguages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string[]>(
                name: "ignored_languages",
                table: "groups",
                type: "text[]",
                nullable: false,
                defaultValueSql: "ARRAY[]::text[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ignored_languages",
                table: "groups");
        }
    }
}
