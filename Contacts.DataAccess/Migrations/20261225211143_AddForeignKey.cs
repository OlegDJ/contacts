using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Contacts.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261225211143_AddForeignKey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_person_CountryId",
            table: "person",
            column: "CountryId");

        migrationBuilder.AddForeignKey(
            name: "FK_person_country_CountryId",
            table: "person",
            column: "CountryId",
            principalTable: "country",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_person_country_CountryId",
            table: "person");

        migrationBuilder.DropIndex(
            name: "IX_person_CountryId",
            table: "person");
    }
}
