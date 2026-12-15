using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnePiece_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class RemoveExpansionName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Expansions_ExpansionName",
                schema: "op",
                table: "Expansions");

            migrationBuilder.DropColumn(
                name: "ExpansionName",
                schema: "op",
                table: "Expansions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExpansionName",
                schema: "op",
                table: "Expansions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Expansions_ExpansionName",
                schema: "op",
                table: "Expansions",
                column: "ExpansionName",
                unique: true);
        }
    }
}
