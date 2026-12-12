using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CruxSuits.Tests.Shared.EntityFramework;

public static class SchemaOnlyMigrationExtensions
{
    public static DbContextOptionsBuilder UseSchemaOnlyMigrations(this DbContextOptionsBuilder options) =>
        options.ReplaceService<IMigrationsSqlGenerator, SchemaOnlyMigrationsSqlGenerator>();
}
