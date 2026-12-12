using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261212005047_LimitContactMessageLengths : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "organization",
            table: "contact_messages",
            type: "character varying(200)",
            maxLength: 200,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "text",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "name",
            table: "contact_messages",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "message",
            table: "contact_messages",
            type: "character varying(5000)",
            maxLength: 5000,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.AlterColumn<string>(
            name: "email",
            table: "contact_messages",
            type: "character varying(254)",
            maxLength: 254,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "organization",
            table: "contact_messages",
            type: "text",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200,
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "name",
            table: "contact_messages",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200);

        migrationBuilder.AlterColumn<string>(
            name: "message",
            table: "contact_messages",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(5000)",
            oldMaxLength: 5000);

        migrationBuilder.AlterColumn<string>(
            name: "email",
            table: "contact_messages",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(254)",
            oldMaxLength: 254);
    }
}
