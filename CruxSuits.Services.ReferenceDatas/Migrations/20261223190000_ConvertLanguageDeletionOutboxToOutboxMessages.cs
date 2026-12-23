using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CruxSuits.Services.ReferenceDatas.Migrations
{
    /// <inheritdoc />
    public partial class ConvertLanguageDeletionOutboxToOutboxMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "LanguageDeletionOutbox",
                newName: "OutboxMessages");

            migrationBuilder.RenameColumn(
                name: "EventId",
                table: "OutboxMessages",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "DeletedAtUtc",
                table: "OutboxMessages",
                newName: "OccurredAtUtc");

            migrationBuilder.DropPrimaryKey(name: "PK_LanguageDeletionOutbox", table: "OutboxMessages");

            migrationBuilder.AddColumn<string>(
                name: "ExchangeName",
                table: "OutboxMessages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Payload",
                table: "OutboxMessages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE [dbo].[OutboxMessages]
                SET [ExchangeName] = N'cruxsuits.language.deleted',
                    [Payload] = (
                        SELECT CONVERT(varchar(36), [Id]) AS [eventId],
                               [LanguageId] AS [languageId],
                               [OccurredAtUtc] AS [deletedAtUtc]
                        FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
                WHERE [ExchangeName] IS NULL OR [Payload] IS NULL;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "ExchangeName",
                table: "OutboxMessages",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Payload",
                table: "OutboxMessages",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.DropColumn(name: "LanguageId", table: "OutboxMessages");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OutboxMessages",
                table: "OutboxMessages",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (
                    SELECT 1
                    FROM [dbo].[OutboxMessages]
                    WHERE [ExchangeName] <> N'cruxsuits.language.deleted'
                       OR ISJSON([Payload]) <> 1
                       OR JSON_VALUE([Payload], '$.languageId') IS NULL
                       OR LEN(JSON_VALUE([Payload], '$.languageId')) > 2)
                    THROW 51000, 'Cannot downgrade OutboxMessages: rows contain events that cannot be represented by LanguageDeletionOutbox.', 1;
                """);

            migrationBuilder.DropPrimaryKey(name: "PK_OutboxMessages", table: "OutboxMessages");

            migrationBuilder.AddColumn<string>(
                name: "LanguageId",
                table: "OutboxMessages",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE [dbo].[OutboxMessages]
                SET [LanguageId] = JSON_VALUE([Payload], '$.languageId');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "LanguageId",
                table: "OutboxMessages",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2)",
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.DropColumn(name: "Payload", table: "OutboxMessages");
            migrationBuilder.DropColumn(name: "ExchangeName", table: "OutboxMessages");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "OutboxMessages",
                newName: "EventId");

            migrationBuilder.RenameColumn(
                name: "OccurredAtUtc",
                table: "OutboxMessages",
                newName: "DeletedAtUtc");

            migrationBuilder.RenameTable(
                name: "OutboxMessages",
                newName: "LanguageDeletionOutbox");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LanguageDeletionOutbox",
                table: "LanguageDeletionOutbox",
                column: "EventId");
        }
    }
}
