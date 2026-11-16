using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArchiArk.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig_page_sections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Website",
                table: "Comments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Page",
                table: "Banners",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Section",
                table: "Abouts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Website",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "Page",
                table: "Banners");

            migrationBuilder.DropColumn(
                name: "Section",
                table: "Abouts");
        }
    }
}
