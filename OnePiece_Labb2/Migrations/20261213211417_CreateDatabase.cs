using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnePiece_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class CreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "op");

            migrationBuilder.CreateTable(
                name: "Collection",
                schema: "op",
                columns: table => new
                {
                    CollectionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CollectionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Collection", x => x.CollectionID);
                });

            migrationBuilder.CreateTable(
                name: "Colors",
                schema: "op",
                columns: table => new
                {
                    ColorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColorName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colors", x => x.ColorID);
                });

            migrationBuilder.CreateTable(
                name: "Expansions",
                schema: "op",
                columns: table => new
                {
                    ExpansionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpansionCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ExpansionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expansions", x => x.ExpansionID);
                });

            migrationBuilder.CreateTable(
                name: "Languages",
                schema: "op",
                columns: table => new
                {
                    LanguageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.LanguageID);
                });

            migrationBuilder.CreateTable(
                name: "Cards",
                schema: "op",
                columns: table => new
                {
                    CardID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    LanguageID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Cost = table.Column<int>(type: "int", nullable: false),
                    ExpansionID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cards", x => x.CardID);
                    table.CheckConstraint("CK_Cards_CostPositive", "[Cost] >= 0");
                    table.ForeignKey(
                        name: "FK_Cards_Expansions_ExpansionID",
                        column: x => x.ExpansionID,
                        principalSchema: "op",
                        principalTable: "Expansions",
                        principalColumn: "ExpansionID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cards_Languages_LanguageID",
                        column: x => x.LanguageID,
                        principalSchema: "op",
                        principalTable: "Languages",
                        principalColumn: "LanguageID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CardColors",
                schema: "op",
                columns: table => new
                {
                    CardID = table.Column<int>(type: "int", nullable: false),
                    ColorID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardColors", x => new { x.CardID, x.ColorID });
                    table.ForeignKey(
                        name: "FK_CardColors_Cards_CardID",
                        column: x => x.CardID,
                        principalSchema: "op",
                        principalTable: "Cards",
                        principalColumn: "CardID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CardColors_Colors_ColorID",
                        column: x => x.ColorID,
                        principalSchema: "op",
                        principalTable: "Colors",
                        principalColumn: "ColorID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CollectionCards",
                schema: "op",
                columns: table => new
                {
                    CollectionID = table.Column<int>(type: "int", nullable: false),
                    CardID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionCards", x => new { x.CollectionID, x.CardID });
                    table.CheckConstraint("CK_CollectionCards_QuantityPositive", "[Quantity] > 0");
                    table.ForeignKey(
                        name: "FK_CollectionCards_Cards_CardID",
                        column: x => x.CardID,
                        principalSchema: "op",
                        principalTable: "Cards",
                        principalColumn: "CardID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CollectionCards_Collection_CollectionID",
                        column: x => x.CollectionID,
                        principalSchema: "op",
                        principalTable: "Collection",
                        principalColumn: "CollectionID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Decks",
                schema: "op",
                columns: table => new
                {
                    DeckID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeckName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LeaderCardID = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Decks", x => x.DeckID);
                    table.CheckConstraint("CK_Decks_DeckName_NotEmpty", "LEN(TRIM([DeckName])) > 0");
                    table.ForeignKey(
                        name: "FK_Decks_Cards_LeaderCardID",
                        column: x => x.LeaderCardID,
                        principalSchema: "op",
                        principalTable: "Cards",
                        principalColumn: "CardID");
                });

            migrationBuilder.CreateTable(
                name: "DeckCards",
                schema: "op",
                columns: table => new
                {
                    DeckID = table.Column<int>(type: "int", nullable: false),
                    CardID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeckCards", x => new { x.DeckID, x.CardID });
                    table.CheckConstraint("CK_DeckCards_QuantityPositive", "[Quantity] > 0");
                    table.ForeignKey(
                        name: "FK_DeckCards_Cards_CardID",
                        column: x => x.CardID,
                        principalSchema: "op",
                        principalTable: "Cards",
                        principalColumn: "CardID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeckCards_Decks_DeckID",
                        column: x => x.DeckID,
                        principalSchema: "op",
                        principalTable: "Decks",
                        principalColumn: "DeckID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CardColors_ColorID",
                schema: "op",
                table: "CardColors",
                column: "ColorID");

            migrationBuilder.CreateIndex(
                name: "IX_Cards_CardNumber_LanguageID",
                schema: "op",
                table: "Cards",
                columns: new[] { "CardNumber", "LanguageID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cards_ExpansionID",
                schema: "op",
                table: "Cards",
                column: "ExpansionID");

            migrationBuilder.CreateIndex(
                name: "IX_Cards_LanguageID",
                schema: "op",
                table: "Cards",
                column: "LanguageID");

            migrationBuilder.CreateIndex(
                name: "IX_CollectionCards_CardID",
                schema: "op",
                table: "CollectionCards",
                column: "CardID");

            migrationBuilder.CreateIndex(
                name: "IX_Colors_ColorName",
                schema: "op",
                table: "Colors",
                column: "ColorName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeckCards_CardID",
                schema: "op",
                table: "DeckCards",
                column: "CardID");

            migrationBuilder.CreateIndex(
                name: "IX_Decks_LeaderCardID",
                schema: "op",
                table: "Decks",
                column: "LeaderCardID");

            migrationBuilder.CreateIndex(
                name: "IX_Expansions_ExpansionCode",
                schema: "op",
                table: "Expansions",
                column: "ExpansionCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Expansions_ExpansionName",
                schema: "op",
                table: "Expansions",
                column: "ExpansionName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Languages_LanguageName",
                schema: "op",
                table: "Languages",
                column: "LanguageName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CardColors",
                schema: "op");

            migrationBuilder.DropTable(
                name: "CollectionCards",
                schema: "op");

            migrationBuilder.DropTable(
                name: "DeckCards",
                schema: "op");

            migrationBuilder.DropTable(
                name: "Colors",
                schema: "op");

            migrationBuilder.DropTable(
                name: "Collection",
                schema: "op");

            migrationBuilder.DropTable(
                name: "Decks",
                schema: "op");

            migrationBuilder.DropTable(
                name: "Cards",
                schema: "op");

            migrationBuilder.DropTable(
                name: "Expansions",
                schema: "op");

            migrationBuilder.DropTable(
                name: "Languages",
                schema: "op");
        }
    }
}
