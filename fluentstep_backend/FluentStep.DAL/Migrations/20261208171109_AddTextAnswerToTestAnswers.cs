using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentStep.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTextAnswerToTestAnswers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TextAnswer",
                table: "TestAnswers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TextAnswer",
                table: "TestAnswers");
        }
    }
}
