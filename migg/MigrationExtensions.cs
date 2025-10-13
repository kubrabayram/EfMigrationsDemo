using Microsoft.EntityFrameworkCore.Migrations;

namespace EFMigrationsDemo.Extensions
{
    public static class MigrationExtensions
    {
        public static void CreateUser(this MigrationBuilder migrationBuilder, string name, string password)
        {
            migrationBuilder.Sql($"CREATE LOGIN [{name}] WITH PASSWORD = '{password}';");
            migrationBuilder.Sql($"CREATE USER [{name}] FOR LOGIN [{name}];");
        }
    }
}
