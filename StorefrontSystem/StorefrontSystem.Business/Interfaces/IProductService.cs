using StorefrontSystem.Business.Dtos;
using StorefrontSystem.Business.Helpers;
using StorefrontSystem.Data.Specifications;
using StorefrontSystem.Entity;

namespace StorefrontSystem.Business.Interfaces
{
    public interface IProductService
    {
        Task<Pagination<ProductToReturnDto>> GetProductsAsync(ProductSpecParams productParams);

        Task<ProductToReturnDto> GetProductByIdAsync(int id);

        Task<Product> Add(Product product);

        Task<bool> Update(Product product);

        Task<bool> Delete(int id);

        Task<IReadOnlyList<ProductBrand>> GetProductBrands();

        Task<IReadOnlyList<ProductType>> GetProductTypes();
    }
}
