using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TobaccoPos.Application.Catalog;
using TobaccoPos.Application.Inventory;
using TobaccoPos.Infrastructure.Catalog;
using TobaccoPos.Infrastructure.Inventory;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IStockReceiptService, StockReceiptService>();
        return services;
    }
}
