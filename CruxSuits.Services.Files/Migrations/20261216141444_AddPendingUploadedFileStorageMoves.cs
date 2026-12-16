using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CruxSuits.Services.Files.Migrations
{
    /// <inheritdoc />
    public partial class AddPendingUploadedFileStorageMoves : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PendingUploadedFileStorageMoves",
                columns: table => new
                {
                    UploadedFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    DestinationPath = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PendingUploadedFileStorageMoves", x => x.UploadedFileId);
                    table.ForeignKey(
                        name: "FK_PendingUploadedFileStorageMoves_UploadedFiles_UploadedFileId",
                        column: x => x.UploadedFileId,
                        principalTable: "UploadedFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PendingUploadedFileStorageMoves");
        }
    }
}
