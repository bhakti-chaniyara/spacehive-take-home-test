using StorefrontSystem.Entity;

namespace StorefrontSystem.Data
{
    public static class DataStore
    {
        // Seeded in-memory products.
        public static List<Product> Products { get; } = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 1000m, Description = "A powerful laptop" },
            new Product { Id = 2, Name = "Phone", Price = 500m, Description = "A smart phone" }
        };

        // Orders stored in-memory.
        public static List<Order> Orders { get; } = new();

        // Simple lock to protect Orders list for concurrent access in this demo
        public static readonly object OrdersLock = new();
    }
}
