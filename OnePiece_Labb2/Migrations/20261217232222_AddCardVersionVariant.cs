using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnePiece_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class AddCardVersionVariant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Variant",
                schema: "op",
                table: "CardVersions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Variant",
                schema: "op",
                table: "CardVersions");
        }
    }
}
