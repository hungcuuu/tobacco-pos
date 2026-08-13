using Microsoft.EntityFrameworkCore;
using TobaccoPos.Domain.Catalog;

namespace TobaccoPos.Infrastructure.Persistence;

public static class DevelopmentDataSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (await dbContext.Products.AnyAsync(cancellationToken)) return;
        var now = DateTime.UtcNow;
        dbContext.Products.AddRange(
            new Product("MARLBORO-RED-PACK", "8930000000001", "Marlboro Red", "Sample Brand", ProductUnit.Pack, 25000m, 32000m, now),
            new Product("SAMPLE-MENTHOL-PACK", "8930000000002", "Sample Menthol", "Demo Tobacco", ProductUnit.Pack, 20000m, 28000m, now),
            new Product("SAMPLE-LIGHT-CARTON", null, "Sample Light Carton", null, ProductUnit.Carton, 240000m, 300000m, now));
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
