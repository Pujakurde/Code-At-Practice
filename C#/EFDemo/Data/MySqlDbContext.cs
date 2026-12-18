using EFDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EFDemo.Data;

public class MySqlDbContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        var configuration = new ConfigurationBuilder()
            .AddUserSecrets("EFDemo-Local-MySql-Connection")
            .AddEnvironmentVariables()
            .Build();
        var connectionString = configuration.GetConnectionString("MySql")
            ?? configuration["EFCODEFIRST_MYSQL_CONNECTION"];

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "MySQL connection string is missing. Set it with: " +
                "dotnet user-secrets set \"ConnectionStrings:MySql\" \"server=localhost;port=3306;user=root;password=<Success@1234#>;database=MydbForEDCODEFirst\" " +
                "--project C#\\EFDemo\\EFDemo.csproj");
        }

        optionsBuilder.UseMySql(connectionString, ServerVersion.Parse("8.0.25-mysql"));
    }
}
