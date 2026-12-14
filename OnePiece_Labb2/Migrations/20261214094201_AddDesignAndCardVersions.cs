using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnePiece_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class AddDesignAndCardVersions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cards_Languages_LanguageID",
                schema: "op",
                table: "Cards");

            migrationBuilder.DropForeignKey(
                name: "FK_CollectionCards_Cards_CardID",
                schema: "op",
                table: "CollectionCards");

            migrationBuilder.DropForeignKey(
                name: "FK_DeckCards_Cards_CardID",
                schema: "op",
                table: "DeckCards");

            migrationBuilder.DropForeignKey(
                name: "FK_Decks_Cards_LeaderCardID",
                schema: "op",
                table: "Decks");

            migrationBuilder.DropIndex(
                name: "IX_Cards_CardNumber_LanguageID",
                schema: "op",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "op",
                table: "Cards");

            migrationBuilder.RenameColumn(
                name: "LeaderCardID",
                schema: "op",
                table: "Decks",
                newName: "LeaderCardVersionID");

            migrationBuilder.RenameIndex(
                name: "IX_Decks_LeaderCardID",
                schema: "op",
                table: "Decks",
                newName: "IX_Decks_LeaderCardVersionID");

            migrationBuilder.RenameColumn(
                name: "CardID",
                schema: "op",
                table: "DeckCards",
                newName: "CardVersionID");

            migrationBuilder.RenameIndex(
                name: "IX_DeckCards_CardID",
                schema: "op",
                table: "DeckCards",
                newName: "IX_DeckCards_CardVersionID");

            migrationBuilder.RenameColumn(
                name: "CardID",
                schema: "op",
                table: "CollectionCards",
                newName: "CardVersionID");

            migrationBuilder.RenameIndex(
                name: "IX_CollectionCards_CardID",
                schema: "op",
                table: "CollectionCards",
                newName: "IX_CollectionCards_CardVersionID");

            migrationBuilder.AlterColumn<int>(
                name: "LanguageID",
                schema: "op",
                table: "Cards",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "Designs",
                schema: "op",
                columns: table => new
                {
                    DesignID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardID = table.Column<int>(type: "int", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "CardVersions",
                schema: "op",
                columns: table => new
                {
                    CardVersionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DesignID = table.Column<int>(type: "int", nullable: false),
                    LanguageID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PictureURL = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardVersions", x => x.CardVersionID);
                    table.ForeignKey(
                        name: "FK_CardVersions_Designs_DesignID",
                        column: x => x.DesignID,
                        principalSchema: "op",
                        principalTable: "Designs",
                        principalColumn: "DesignID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CardVersions_Languages_LanguageID",
                        column: x => x.LanguageID,
                        principalSchema: "op",
                        principalTable: "Languages",
                        principalColumn: "LanguageID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CardVersions_DesignID",
                schema: "op",
                table: "CardVersions",
                column: "DesignID");

            migrationBuilder.CreateIndex(
                name: "IX_CardVersions_LanguageID",
                schema: "op",
                table: "CardVersions",
                column: "LanguageID");

            migrationBuilder.CreateIndex(
                name: "IX_Designs_CardID",
                schema: "op",
                table: "Designs",
                column: "CardID");

            migrationBuilder.AddForeignKey(
                name: "FK_Cards_Languages_LanguageID",
                schema: "op",
                table: "Cards",
                column: "LanguageID",
                principalSchema: "op",
                principalTable: "Languages",
                principalColumn: "LanguageID");

            migrationBuilder.AddForeignKey(
                name: "FK_CollectionCards_CardVersions_CardVersionID",
                schema: "op",
                table: "CollectionCards",
                column: "CardVersionID",
                principalSchema: "op",
                principalTable: "CardVersions",
                principalColumn: "CardVersionID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DeckCards_CardVersions_CardVersionID",
                schema: "op",
                table: "DeckCards",
                column: "CardVersionID",
                principalSchema: "op",
                principalTable: "CardVersions",
                principalColumn: "CardVersionID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Decks_CardVersions_LeaderCardVersionID",
                schema: "op",
                table: "Decks",
                column: "LeaderCardVersionID",
                principalSchema: "op",
                principalTable: "CardVersions",
                principalColumn: "CardVersionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cards_Languages_LanguageID",
                schema: "op",
                table: "Cards");

            migrationBuilder.DropForeignKey(
                name: "FK_CollectionCards_CardVersions_CardVersionID",
                schema: "op",
                table: "CollectionCards");

            migrationBuilder.DropForeignKey(
                name: "FK_DeckCards_CardVersions_CardVersionID",
                schema: "op",
                table: "DeckCards");

            migrationBuilder.DropForeignKey(
                name: "FK_Decks_CardVersions_LeaderCardVersionID",
                schema: "op",
                table: "Decks");

            migrationBuilder.DropTable(
                name: "CardVersions",
                schema: "op");

            migrationBuilder.DropTable(
                name: "Designs",
                schema: "op");

            migrationBuilder.RenameColumn(
                name: "LeaderCardVersionID",
                schema: "op",
                table: "Decks",
                newName: "LeaderCardID");

            migrationBuilder.RenameIndex(
                name: "IX_Decks_LeaderCardVersionID",
                schema: "op",
                table: "Decks",
                newName: "IX_Decks_LeaderCardID");

            migrationBuilder.RenameColumn(
                name: "CardVersionID",
                schema: "op",
                table: "DeckCards",
                newName: "CardID");

            migrationBuilder.RenameIndex(
                name: "IX_DeckCards_CardVersionID",
                schema: "op",
                table: "DeckCards",
                newName: "IX_DeckCards_CardID");

            migrationBuilder.RenameColumn(
                name: "CardVersionID",
                schema: "op",
                table: "CollectionCards",
                newName: "CardID");

            migrationBuilder.RenameIndex(
                name: "IX_CollectionCards_CardVersionID",
                schema: "op",
                table: "CollectionCards",
                newName: "IX_CollectionCards_CardID");

            migrationBuilder.AlterColumn<int>(
                name: "LanguageID",
                schema: "op",
                table: "Cards",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "op",
                table: "Cards",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Cards_CardNumber_LanguageID",
                schema: "op",
                table: "Cards",
                columns: new[] { "CardNumber", "LanguageID" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Cards_Languages_LanguageID",
                schema: "op",
                table: "Cards",
                column: "LanguageID",
                principalSchema: "op",
                principalTable: "Languages",
                principalColumn: "LanguageID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CollectionCards_Cards_CardID",
                schema: "op",
                table: "CollectionCards",
                column: "CardID",
                principalSchema: "op",
                principalTable: "Cards",
                principalColumn: "CardID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DeckCards_Cards_CardID",
                schema: "op",
                table: "DeckCards",
                column: "CardID",
                principalSchema: "op",
                principalTable: "Cards",
                principalColumn: "CardID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Decks_Cards_LeaderCardID",
                schema: "op",
                table: "Decks",
                column: "LeaderCardID",
                principalSchema: "op",
                principalTable: "Cards",
                principalColumn: "CardID");
        }
    }
}
