using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilmMax.Migrations
{
    /// <inheritdoc />
    public partial class AddAfisUrlToFilm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AfisUrl",
                table: "Filmler",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AfisUrl",
                table: "Filmler");
        }
    }
}
