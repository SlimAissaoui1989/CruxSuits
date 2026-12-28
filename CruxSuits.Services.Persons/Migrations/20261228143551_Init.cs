using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CruxSuits.Services.Persons.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AddressTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsNaturalPersonAddressType = table.Column<bool>(type: "bit", nullable: false),
                    IsOrganisationAddressType = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BankAccountTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsNaturalPersonBankAccountType = table.Column<bool>(type: "bit", nullable: false),
                    IsOrganisationBankAccountType = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAccountTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EMailTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsNaturalPersonEMailType = table.Column<bool>(type: "bit", nullable: false),
                    IsOrganisationEMailType = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMailTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Genders",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NaturalPersonFiscalProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaxIdentificationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CountryId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    VatCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CategoryCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SecondaryEstablishmentNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RegisteredName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    FiscalAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PrimaryActivity = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ActivityStartDate = table.Column<DateTime>(type: "Date", nullable: true),
                    ActivityDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IssuingTaxOffice = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IssuedDate = table.Column<DateTime>(type: "Date", nullable: true),
                    Files = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NaturalPersonFiscalProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NaturalPersonIdentityTypes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NaturalPersonIdentityTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrganisationLegalIdentityTypes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganisationLegalIdentityTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrganisationTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganisationTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PhoneTypes",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhoneTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Traces",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TableId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IpAdress = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Browser = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OS = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Device = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Traces", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AddressTypeNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    AddressTypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddressTypeNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AddressTypeNames_AddressTypes_AddressTypeId",
                        column: x => x.AddressTypeId,
                        principalTable: "AddressTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankAccountTypeNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    BankAccountTypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAccountTypeNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankAccountTypeNames_BankAccountTypes_BankAccountTypeId",
                        column: x => x.BankAccountTypeId,
                        principalTable: "BankAccountTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EMailTypeNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    EMailTypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMailTypeNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMailTypeNames_EMailTypes_EMailTypeId",
                        column: x => x.EMailTypeId,
                        principalTable: "EMailTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GenderNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    GenderId = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenderNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GenderNames_Genders_GenderId",
                        column: x => x.GenderId,
                        principalTable: "Genders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NaturalPersonIdentityTypeNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    NaturalPersonIdentityTypeId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NaturalPersonIdentityTypeNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NaturalPersonIdentityTypeNames_NaturalPersonIdentityTypes_NaturalPersonIdentityTypeId",
                        column: x => x.NaturalPersonIdentityTypeId,
                        principalTable: "NaturalPersonIdentityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganisationLegalIdentityTypeNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    OrganisationLegalIdentityTypeId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganisationLegalIdentityTypeNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganisationLegalIdentityTypeNames_OrganisationLegalIdentityTypes_OrganisationLegalIdentityTypeId",
                        column: x => x.OrganisationLegalIdentityTypeId,
                        principalTable: "OrganisationLegalIdentityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganisationTypeNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    OrganisationTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganisationTypeNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganisationTypeNames_OrganisationTypes_OrganisationTypeId",
                        column: x => x.OrganisationTypeId,
                        principalTable: "OrganisationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PersonBase",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    FileIds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Discriminator = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    BirthDate = table.Column<DateTime>(type: "Date", nullable: true),
                    BirthLocalityId = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    GenderId = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    NationalityId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    NaturalPersonFiscalProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HasFiscalIdentity = table.Column<bool>(type: "bit", nullable: true),
                    AlternateName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OrganisationTypeId = table.Column<int>(type: "int", nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonBase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonBase_Genders_GenderId",
                        column: x => x.GenderId,
                        principalTable: "Genders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonBase_NaturalPersonFiscalProfiles_NaturalPersonFiscalProfileId",
                        column: x => x.NaturalPersonFiscalProfileId,
                        principalTable: "NaturalPersonFiscalProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PersonBase_OrganisationTypes_OrganisationTypeId",
                        column: x => x.OrganisationTypeId,
                        principalTable: "OrganisationTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhoneTypeNames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    PhoneTypeId = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhoneTypeNames", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhoneTypeNames_PhoneTypes_PhoneTypeId",
                        column: x => x.PhoneTypeId,
                        principalTable: "PhoneTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AddressString = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    LocalityId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonBaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AddressTypeId = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Addresses_AddressTypes_AddressTypeId",
                        column: x => x.AddressTypeId,
                        principalTable: "AddressTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Addresses_PersonBase_PersonBaseId",
                        column: x => x.PersonBaseId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BankAccounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iban = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CountryId = table.Column<int>(type: "int", nullable: false),
                    PersonBaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankAccountTypeId = table.Column<int>(type: "int", nullable: true),
                    Files = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BankAccounts_BankAccountTypes_BankAccountTypeId",
                        column: x => x.BankAccountTypeId,
                        principalTable: "BankAccountTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BankAccounts_PersonBase_PersonBaseId",
                        column: x => x.PersonBaseId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EMails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EMailAddress = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsValid = table.Column<bool>(type: "bit", nullable: false),
                    PersonBaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EMailTypeId = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EMails_EMailTypes_EMailTypeId",
                        column: x => x.EMailTypeId,
                        principalTable: "EMailTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EMails_PersonBase_PersonBaseId",
                        column: x => x.PersonBaseId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NaturalPersonIdentities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Number = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PersonIdentityTypeId = table.Column<string>(type: "nvarchar(10)", nullable: false),
                    IssuedDate = table.Column<DateTime>(type: "Date", nullable: false),
                    ExpiredDate = table.Column<DateTime>(type: "Date", nullable: true),
                    IsExpired = table.Column<bool>(type: "bit", nullable: false),
                    Files = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NaturalPersonIdentities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NaturalPersonIdentities_NaturalPersonIdentityTypes_PersonIdentityTypeId",
                        column: x => x.PersonIdentityTypeId,
                        principalTable: "NaturalPersonIdentityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_NaturalPersonIdentities_PersonBase_PersonId",
                        column: x => x.PersonId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganisationContacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsResponsible = table.Column<bool>(type: "bit", nullable: false),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganisationContacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganisationContacts_PersonBase_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrganisationContacts_PersonBase_PersonId",
                        column: x => x.PersonId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrganisationLegalIdentities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdentificationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CountryId = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    IssuingAuthority = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CompanyLegalIdentityTypeId = table.Column<string>(type: "nvarchar(10)", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "Date", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "Date", nullable: true),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Files = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganisationLegalIdentities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganisationLegalIdentities_OrganisationLegalIdentityTypes_CompanyLegalIdentityTypeId",
                        column: x => x.CompanyLegalIdentityTypeId,
                        principalTable: "OrganisationLegalIdentityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrganisationLegalIdentities_PersonBase_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Phones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CountryId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PhoneTypeId = table.Column<string>(type: "nvarchar(3)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IsValid = table.Column<bool>(type: "bit", nullable: false),
                    PersonBaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Phones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Phones_PersonBase_PersonBaseId",
                        column: x => x.PersonBaseId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Phones_PhoneTypes_PhoneTypeId",
                        column: x => x.PhoneTypeId,
                        principalTable: "PhoneTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Websites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    PersonBaseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastUpdatedUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    LastUpdatedUserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Websites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Websites_PersonBase_PersonBaseId",
                        column: x => x.PersonBaseId,
                        principalTable: "PersonBase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AddressTypes",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "IsDeleted", "IsNaturalPersonAddressType", "IsOrganisationAddressType", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, false, true, null, null, null },
                    { 2, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, false, true, null, null, null },
                    { 3, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, false, true, null, null, null },
                    { 4, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, false, null, null, null },
                    { 5, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, false, null, null, null },
                    { 6, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "BankAccountTypes",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "IsDeleted", "IsNaturalPersonBankAccountType", "IsOrganisationBankAccountType", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, true, null, null, null },
                    { 2, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, true, null, null, null },
                    { 3, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, false, true, null, null, null },
                    { 4, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "EMailTypes",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "IsDeleted", "IsNaturalPersonEMailType", "IsOrganisationEMailType", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, false, null, null, null },
                    { 2, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, true, true, null, null, null },
                    { 3, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, false, true, null, null, null },
                    { 4, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, false, true, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "Genders",
                column: "Id",
                values: new object[]
                {
                    "F",
                    "M"
                });

            migrationBuilder.InsertData(
                table: "NaturalPersonIdentityTypes",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "IsDeleted", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName" },
                values: new object[,]
                {
                    { "DL", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "ID", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "PASS", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "RC", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "OrganisationLegalIdentityTypes",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "IsDeleted", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName" },
                values: new object[,]
                {
                    { "LEI", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "LIC", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "REG", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "TAX", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "VAT", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "OrganisationTypes",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "IsDeleted", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { 2, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { 3, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "PersonBase",
                columns: new[] { "Id", "BirthDate", "BirthLocalityId", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "Discriminator", "DisplayName", "FileIds", "FirstName", "GenderId", "HasFiscalIdentity", "IsDeleted", "LastName", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "NationalityId", "NaturalPersonFiscalProfileId" },
                values: new object[] { new Guid("00000001-0001-0001-0001-000000000001"), null, null, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, "NaturalPerson", "Slim Aissaoui", null, "Slim", null, false, false, "Aissaoui", null, null, null, null, null });

            migrationBuilder.InsertData(
                table: "PhoneTypes",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "DeletedDate", "DeletedUserId", "DeletedUserName", "IsDeleted", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName" },
                values: new object[,]
                {
                    { "Fax", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "Hom", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "Mob", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null },
                    { "Wrk", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, null, null, false, null, null, null }
                });

            migrationBuilder.InsertData(
                table: "AddressTypeNames",
                columns: new[] { "Id", "AddressTypeId", "CreatedDate", "CreatedUserId", "CreatedUserName", "LanguageId", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Registered Office" },
                    { 2, 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Siège social" },
                    { 3, 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "المكتب المسجل" },
                    { 4, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Billing" },
                    { 5, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Facturation" },
                    { 6, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "الفوترة" },
                    { 7, 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Shipping" },
                    { 8, 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Expédition" },
                    { 9, 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "الشحن" },
                    { 10, 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Home" },
                    { 11, 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Domicile" },
                    { 12, 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "المنزل" },
                    { 13, 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Work" },
                    { 14, 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Travail" },
                    { 15, 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "العمل" },
                    { 16, 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Mailing" },
                    { 17, 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Adresse postale" },
                    { 18, 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "العنوان البريدي" }
                });

            migrationBuilder.InsertData(
                table: "BankAccountTypeNames",
                columns: new[] { "Id", "BankAccountTypeId", "CreatedDate", "CreatedUserId", "CreatedUserName", "LanguageId", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Name" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Current account" },
                    { 2, 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Compte courant" },
                    { 3, 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "حساب جاري" },
                    { 4, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Savings account" },
                    { 5, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Compte d'épargne" },
                    { 6, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "حساب توفير" },
                    { 7, 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Business account" },
                    { 8, 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Compte professionnel" },
                    { 9, 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "حساب أعمال" },
                    { 10, 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Joint account" },
                    { 11, 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Compte joint" },
                    { 12, 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "حساب مشترك" }
                });

            migrationBuilder.InsertData(
                table: "EMailTypeNames",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "EMailTypeId", "LanguageId", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1, "en", null, null, null, "Personal" },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1, "fr", null, null, null, "Personnel" },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1, "ar", null, null, null, "شخصي" },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2, "en", null, null, null, "Work" },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2, "fr", null, null, null, "Professionnel" },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 2, "ar", null, null, null, "العمل" },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 3, "en", null, null, null, "General contact" },
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 3, "fr", null, null, null, "Contact général" },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 3, "ar", null, null, null, "الاتصال العام" },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 4, "en", null, null, null, "Billing" },
                    { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 4, "fr", null, null, null, "Facturation" },
                    { 12, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 4, "ar", null, null, null, "الفوترة" }
                });

            migrationBuilder.InsertData(
                table: "EMails",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "EMailAddress", "EMailTypeId", "IsValid", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Note", "PersonBaseId" },
                values: new object[] { 1, new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "slim.aissaoui89@gmail.com", null, true, null, null, null, null, new Guid("00000001-0001-0001-0001-000000000001") });

            migrationBuilder.InsertData(
                table: "GenderNames",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "GenderId", "LanguageId", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "M", "en", null, null, null, "Male" },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "M", "fr", null, null, null, "Masculin" },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "M", "ar", null, null, null, "ذكر" },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "F", "en", null, null, null, "Female" },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "F", "fr", null, null, null, "Féminin" },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "F", "ar", null, null, null, "أنثى" }
                });

            migrationBuilder.InsertData(
                table: "NaturalPersonIdentityTypeNames",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "LanguageId", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Name", "NaturalPersonIdentityTypeId" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Passport", "PASS" },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Passeport", "PASS" },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "جواز سفر", "PASS" },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Identity card", "ID" },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Carte d'identité", "ID" },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "بطاقة الهوية", "ID" },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Driving licence", "DL" },
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Permis de conduire", "DL" },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "رخصة القيادة", "DL" },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Residence card", "RC" },
                    { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Carte de séjour", "RC" },
                    { 12, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "بطاقة الإقامة", "RC" }
                });

            migrationBuilder.InsertData(
                table: "OrganisationLegalIdentityTypeNames",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "LanguageId", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Name", "OrganisationLegalIdentityTypeId" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Registration number", "REG" },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Numéro d'immatriculation", "REG" },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "رقم التسجيل", "REG" },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Tax identification number", "TAX" },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Matricule fiscal", "TAX" },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "المعرف الجبائي", "TAX" },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "VAT number", "VAT" },
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Numéro de TVA", "VAT" },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "رقم التسجيل في الأداء على القيمة المضافة", "VAT" },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Legal entity identifier", "LEI" },
                    { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Identifiant d'entité juridique", "LEI" },
                    { 12, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "معرف الكيان القانوني", "LEI" },
                    { 13, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Licence number", "LIC" },
                    { 14, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Numéro de licence", "LIC" },
                    { 15, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "رقم الترخيص", "LIC" }
                });

            migrationBuilder.InsertData(
                table: "OrganisationTypeNames",
                columns: new[] { "Id", "LanguageId", "Name", "OrganisationTypeId" },
                values: new object[,]
                {
                    { 1, "en", "Commercial company", 1 },
                    { 2, "fr", "Société commerciale", 1 },
                    { 3, "ar", "شركة تجارية", 1 },
                    { 4, "en", "Non-profit organisation", 2 },
                    { 5, "fr", "Organisation à but non lucratif", 2 },
                    { 6, "ar", "منظمة غير ربحية", 2 },
                    { 7, "en", "Government agency", 3 },
                    { 8, "fr", "Organisme gouvernemental", 3 },
                    { 9, "ar", "جهة حكومية", 3 }
                });

            migrationBuilder.InsertData(
                table: "PhoneTypeNames",
                columns: new[] { "Id", "CreatedDate", "CreatedUserId", "CreatedUserName", "LanguageId", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Name", "PhoneTypeId" },
                values: new object[,]
                {
                    { 1, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Mobile", "Mob" },
                    { 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Mobile", "Mob" },
                    { 3, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "هاتف محمول", "Mob" },
                    { 4, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Home", "Hom" },
                    { 5, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Domicile", "Hom" },
                    { 6, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "هاتف المنزل", "Hom" },
                    { 7, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Work", "Wrk" },
                    { 8, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Travail", "Wrk" },
                    { 9, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "هاتف العمل", "Wrk" },
                    { 10, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "en", null, null, null, "Fax", "Fax" },
                    { 11, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "fr", null, null, null, "Fax", "Fax" },
                    { 12, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "ar", null, null, null, "فاكس", "Fax" }
                });

            migrationBuilder.InsertData(
                table: "Phones",
                columns: new[] { "Id", "CountryId", "CreatedDate", "CreatedUserId", "CreatedUserName", "Description", "FullNumber", "IsValid", "LastUpdatedDate", "LastUpdatedUserId", "LastUpdatedUserName", "Note", "Number", "PersonBaseId", "PhoneTypeId" },
                values: new object[] { 1, "TN", new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, null, "+216 58 890 780", true, null, null, null, null, "58 890 780", new Guid("00000001-0001-0001-0001-000000000001"), "Mob" });

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_AddressTypeId",
                table: "Addresses",
                column: "AddressTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Addresses_PersonBaseId",
                table: "Addresses",
                column: "PersonBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_AddressTypeNames_AddressTypeId_LanguageId",
                table: "AddressTypeNames",
                columns: new[] { "AddressTypeId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_BankAccountTypeId",
                table: "BankAccounts",
                column: "BankAccountTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_Iban",
                table: "BankAccounts",
                column: "Iban",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BankAccounts_PersonBaseId",
                table: "BankAccounts",
                column: "PersonBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_BankAccountTypeNames_BankAccountTypeId_LanguageId",
                table: "BankAccountTypeNames",
                columns: new[] { "BankAccountTypeId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMails_EMailAddress",
                table: "EMails",
                column: "EMailAddress",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EMails_EMailTypeId",
                table: "EMails",
                column: "EMailTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EMails_PersonBaseId",
                table: "EMails",
                column: "PersonBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_EMailTypeNames_EMailTypeId_LanguageId",
                table: "EMailTypeNames",
                columns: new[] { "EMailTypeId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GenderNames_GenderId_LanguageId",
                table: "GenderNames",
                columns: new[] { "GenderId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NaturalPersonIdentities_FullNumber",
                table: "NaturalPersonIdentities",
                column: "FullNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NaturalPersonIdentities_PersonId",
                table: "NaturalPersonIdentities",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_NaturalPersonIdentities_PersonIdentityTypeId",
                table: "NaturalPersonIdentities",
                column: "PersonIdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_NaturalPersonIdentityTypeNames_NaturalPersonIdentityTypeId_LanguageId",
                table: "NaturalPersonIdentityTypeNames",
                columns: new[] { "NaturalPersonIdentityTypeId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganisationContacts_CompanyId",
                table: "OrganisationContacts",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganisationContacts_PersonId_CompanyId",
                table: "OrganisationContacts",
                columns: new[] { "PersonId", "CompanyId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrganisationLegalIdentities_CompanyId",
                table: "OrganisationLegalIdentities",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganisationLegalIdentities_CompanyLegalIdentityTypeId",
                table: "OrganisationLegalIdentities",
                column: "CompanyLegalIdentityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganisationLegalIdentities_CountryId_CompanyLegalIdentityTypeId_IdentificationNumber",
                table: "OrganisationLegalIdentities",
                columns: new[] { "CountryId", "CompanyLegalIdentityTypeId", "IdentificationNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganisationLegalIdentityTypeNames_OrganisationLegalIdentityTypeId_LanguageId",
                table: "OrganisationLegalIdentityTypeNames",
                columns: new[] { "OrganisationLegalIdentityTypeId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganisationTypeNames_OrganisationTypeId_LanguageId",
                table: "OrganisationTypeNames",
                columns: new[] { "OrganisationTypeId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonBase_GenderId",
                table: "PersonBase",
                column: "GenderId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonBase_NaturalPersonFiscalProfileId",
                table: "PersonBase",
                column: "NaturalPersonFiscalProfileId",
                unique: true,
                filter: "[NaturalPersonFiscalProfileId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PersonBase_OrganisationTypeId",
                table: "PersonBase",
                column: "OrganisationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_FullNumber",
                table: "Phones",
                column: "FullNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Phones_PersonBaseId",
                table: "Phones",
                column: "PersonBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Phones_PhoneTypeId",
                table: "Phones",
                column: "PhoneTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_PhoneTypeNames_PhoneTypeId_LanguageId",
                table: "PhoneTypeNames",
                columns: new[] { "PhoneTypeId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Traces_TableName_TableId",
                table: "Traces",
                columns: new[] { "TableName", "TableId" });

            migrationBuilder.CreateIndex(
                name: "IX_Websites_PersonBaseId",
                table: "Websites",
                column: "PersonBaseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Addresses");

            migrationBuilder.DropTable(
                name: "AddressTypeNames");

            migrationBuilder.DropTable(
                name: "BankAccounts");

            migrationBuilder.DropTable(
                name: "BankAccountTypeNames");

            migrationBuilder.DropTable(
                name: "EMails");

            migrationBuilder.DropTable(
                name: "EMailTypeNames");

            migrationBuilder.DropTable(
                name: "GenderNames");

            migrationBuilder.DropTable(
                name: "NaturalPersonIdentities");

            migrationBuilder.DropTable(
                name: "NaturalPersonIdentityTypeNames");

            migrationBuilder.DropTable(
                name: "OrganisationContacts");

            migrationBuilder.DropTable(
                name: "OrganisationLegalIdentities");

            migrationBuilder.DropTable(
                name: "OrganisationLegalIdentityTypeNames");

            migrationBuilder.DropTable(
                name: "OrganisationTypeNames");

            migrationBuilder.DropTable(
                name: "Phones");

            migrationBuilder.DropTable(
                name: "PhoneTypeNames");

            migrationBuilder.DropTable(
                name: "Traces");

            migrationBuilder.DropTable(
                name: "Websites");

            migrationBuilder.DropTable(
                name: "AddressTypes");

            migrationBuilder.DropTable(
                name: "BankAccountTypes");

            migrationBuilder.DropTable(
                name: "EMailTypes");

            migrationBuilder.DropTable(
                name: "NaturalPersonIdentityTypes");

            migrationBuilder.DropTable(
                name: "OrganisationLegalIdentityTypes");

            migrationBuilder.DropTable(
                name: "PhoneTypes");

            migrationBuilder.DropTable(
                name: "PersonBase");

            migrationBuilder.DropTable(
                name: "Genders");

            migrationBuilder.DropTable(
                name: "NaturalPersonFiscalProfiles");

            migrationBuilder.DropTable(
                name: "OrganisationTypes");
        }
    }
}
