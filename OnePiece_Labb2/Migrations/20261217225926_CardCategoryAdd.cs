using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnePiece_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class CardCategoryAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                schema: "op",
                table: "Cards",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                schema: "op",
                table: "Cards");
        }
    }
}
