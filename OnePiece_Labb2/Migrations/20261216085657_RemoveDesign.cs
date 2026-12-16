using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnePiece_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDesign : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardVersions_Designs_DesignID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.DropTable(
                name: "Designs",
                schema: "op");

            migrationBuilder.DropIndex(
                name: "IX_CardVersions_DesignID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.DropColumn(
                name: "DesignID",
                schema: "op",
                table: "CardVersions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DesignID",
                schema: "op",
                table: "CardVersions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Designs",
                schema: "op",
                columns: table => new
                {
                    DesignID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardID = table.Column<int>(type: "int", nullable: false),
                    ExternalID = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designs", x => x.DesignID);
                    table.ForeignKey(
                        name: "FK_Designs_Cards_CardID",
                        column: x => x.CardID,
                        principalSchema: "op",
                        principalTable: "Cards",
                        principalColumn: "CardID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CardVersions_DesignID",
                schema: "op",
                table: "CardVersions",
                column: "DesignID");

            migrationBuilder.CreateIndex(
                name: "IX_Designs_CardID",
                schema: "op",
                table: "Designs",
                column: "CardID");

            migrationBuilder.CreateIndex(
                name: "IX_Designs_ExternalID",
                schema: "op",
                table: "Designs",
                column: "ExternalID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CardVersions_Designs_DesignID",
                schema: "op",
                table: "CardVersions",
                column: "DesignID",
                principalSchema: "op",
                principalTable: "Designs",
                principalColumn: "DesignID");
        }
    }
}
