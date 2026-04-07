using System.Text.Json;
using StorefrontSystem.Entity;
using StorefrontSystem.Entity.OrderAggregate;

namespace StorefrontSystem.Data
{
    public class StoreContextSeed
    {
        public static async Task SeedAsync(StoreContext context)
        {
            var basePath = AppContext.BaseDirectory;

            if (!context.ProductBrands.Any())
            {
                var brandsData = File.ReadAllText(Path.Combine(basePath, "SeedData", "brands.json"));
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
                context.ProductBrands.AddRange(brands);
            }

            if (!context.ProductTypes.Any())
            {
                var typesData = File.ReadAllText(Path.Combine(basePath, "SeedData", "types.json"));
                var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);
                context.ProductTypes.AddRange(types);
            }

            if (!context.Products.Any())
            {
                var productsData = File.ReadAllText(Path.Combine(basePath, "SeedData", "products.json"));
                var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                context.Products.AddRange(products);
            }

            if (!context.DeliveryMethods.Any())
            {
                var deliveryData = File.ReadAllText(Path.Combine(basePath, "SeedData", "delivery.json"));
                var methods = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliveryData);
                context.DeliveryMethods.AddRange(methods);
            }

            if (context.ChangeTracker.HasChanges()) await context.SaveChangesAsync();
        }
    }
}