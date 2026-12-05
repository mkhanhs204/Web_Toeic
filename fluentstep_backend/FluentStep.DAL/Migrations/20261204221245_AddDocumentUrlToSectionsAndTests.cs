using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentStep.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentUrlToSectionsAndTests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DocumentUrl",
                table: "Tests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentUrl",
                table: "Sections",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentUrl",
                table: "Tests");

            migrationBuilder.DropColumn(
                name: "DocumentUrl",
                table: "Sections");
        }
    }
}
