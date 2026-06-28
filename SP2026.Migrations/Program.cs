using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SP2026.Infrastructure;

namespace SP2026.Migrations;

public partial class Program
{
    private static void Main(string[] args)
    {
        var databaseSettingsPath = Path.Combine(AppContext.BaseDirectory, "Configurations", "database-settings.json");
        var databaseSettingsJson = File.ReadAllText(databaseSettingsPath);
        var databaseSettings = JsonSerializer.Deserialize<DatabaseSettings>(databaseSettingsJson)
            ?? throw new InvalidOperationException("Database settings could not be loaded.");

        if (string.IsNullOrWhiteSpace(databaseSettings.ConnectionString))
        {
            throw new InvalidOperationException("Database connection string is missing.");
        }

        var options = new DbContextOptionsBuilder<MyDbContext>()
            .UseSqlServer(databaseSettings.ConnectionString)
            .Options;

        using (var dbContext = new MyDbContext(options))
        {
            dbContext.Database.Migrate();
        }
    }
}               