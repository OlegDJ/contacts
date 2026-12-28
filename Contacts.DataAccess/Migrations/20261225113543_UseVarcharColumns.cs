using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Contacts.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261225113543_UseVarcharColumns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "PhoneNumber",
            table: "person",
            type: "varchar(20)",
            unicode: false,
            maxLength: 20,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Gender",
            table: "person",
            type: "varchar(20)",
            unicode: false,
            maxLength: 20,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(20)",
            oldMaxLength: 20,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "PhoneCode",
            table: "country",
            type: "varchar(5)",
            unicode: false,
            maxLength: 5,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(5)",
            oldMaxLength: 5,
            oldNullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "PhoneNumber",
            table: "person",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "varchar(20)",
            oldUnicode: false,
            oldMaxLength: 20,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Gender",
            table: "person",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "varchar(20)",
            oldUnicode: false,
            oldMaxLength: 20,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "PhoneCode",
            table: "country",
            type: "nvarchar(5)",
            maxLength: 5,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "varchar(5)",
            oldUnicode: false,
            oldMaxLength: 5,
            oldNullable: true);
    }
}
