using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem;

public static class ProgramExtensions
{
    public static async Task<WebApplication> MigrateAndSeedAsnyc(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

        logger.LogInformation("Applying database migrations");
        await dbContext.Database.MigrateAsync();

        var folderPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

        await ClinicDataSeeder.SeedAsync(dbContext, folderPath, logger);

        return app;
    }
}
