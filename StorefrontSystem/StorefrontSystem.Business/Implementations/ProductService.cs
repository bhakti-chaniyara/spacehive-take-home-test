using StorefrontSystem.Business.Interfaces;
using StorefrontSystem.Data;
using StorefrontSystem.Entity;

namespace StorefrontSystem.Business.Implementations
{
    public class ProductService : IProductService
    {
        public IEnumerable<Product> GetAll()
        {
            return DataStore.Products
                .Where(p => p.IsActive)
                .Select(p => p).ToList();
        }

        public Product? GetById(int id)
        {
            return DataStore.Products.FirstOrDefault(p => p.Id == id && p.IsActive);
        }

        public Product Add(Product product)
        {
            var nextId = DataStore.Products.Any() ? DataStore.Products.Max(p => p.Id) + 1 : 1;
            product.Id = nextId;
            product.CreatedAt = DateTime.UtcNow;
            DataStore.Products.Add(product);

            return product;
        }

        public bool Update(Product product)
        {
            var existing = DataStore.Products.FirstOrDefault(p => p.Id == product.Id);
            if (existing == null) return false;

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.ModifiedAt = DateTime.UtcNow;

            return true;
        }

        public bool Delete(int id)
        {
            var existing = DataStore.Products.FirstOrDefault(p => p.Id == id);
            if (existing == null) return false;

            existing.IsActive = false;

            return true;
        }
    }
}
