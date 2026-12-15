using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnePiece_Labb2.Migrations
{
    /// <inheritdoc />
    public partial class AddCardVersionCardRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardVersions_Designs_DesignID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.AlterColumn<string>(
                name: "ExternalID",
                schema: "op",
                table: "Designs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ExternalID",
                schema: "op",
                table: "CardVersions",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "DesignID",
                schema: "op",
                table: "CardVersions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "CardID",
                schema: "op",
                table: "CardVersions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "ExternalID",
                schema: "op",
                table: "Cards",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Designs_ExternalID",
                schema: "op",
                table: "Designs",
                column: "ExternalID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CardVersions_CardID",
                schema: "op",
                table: "CardVersions",
                column: "CardID");

            migrationBuilder.CreateIndex(
                name: "IX_CardVersions_ExternalID",
                schema: "op",
                table: "CardVersions",
                column: "ExternalID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cards_CardNumber",
                schema: "op",
                table: "Cards",
                column: "CardNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cards_ExternalID",
                schema: "op",
                table: "Cards",
                column: "ExternalID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CardVersions_Cards_CardID",
                schema: "op",
                table: "CardVersions",
                column: "CardID",
                principalSchema: "op",
                principalTable: "Cards",
                principalColumn: "CardID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CardVersions_Designs_DesignID",
                schema: "op",
                table: "CardVersions",
                column: "DesignID",
                principalSchema: "op",
                principalTable: "Designs",
                principalColumn: "DesignID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardVersions_Cards_CardID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.DropForeignKey(
                name: "FK_CardVersions_Designs_DesignID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.DropIndex(
                name: "IX_Designs_ExternalID",
                schema: "op",
                table: "Designs");

            migrationBuilder.DropIndex(
                name: "IX_CardVersions_CardID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.DropIndex(
                name: "IX_CardVersions_ExternalID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.DropIndex(
                name: "IX_Cards_CardNumber",
                schema: "op",
                table: "Cards");

            migrationBuilder.DropIndex(
                name: "IX_Cards_ExternalID",
                schema: "op",
                table: "Cards");

            migrationBuilder.DropColumn(
                name: "CardID",
                schema: "op",
                table: "CardVersions");

            migrationBuilder.AlterColumn<string>(
                name: "ExternalID",
                schema: "op",
                table: "Designs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ExternalID",
                schema: "op",
                table: "CardVersions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<int>(
                name: "DesignID",
                schema: "op",
                table: "CardVersions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExternalID",
                schema: "op",
                table: "Cards",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_CardVersions_Designs_DesignID",
                schema: "op",
                table: "CardVersions",
                column: "DesignID",
                principalSchema: "op",
                principalTable: "Designs",
                principalColumn: "DesignID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
