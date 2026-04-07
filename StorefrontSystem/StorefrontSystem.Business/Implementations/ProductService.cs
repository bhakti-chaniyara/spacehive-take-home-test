using AutoMapper;
using StorefrontSystem.Business.Dtos;
using StorefrontSystem.Business.Helpers;
using StorefrontSystem.Business.Interfaces;
using StorefrontSystem.Data.Interfaces;
using StorefrontSystem.Data.Specifications;
using StorefrontSystem.Entity;

namespace StorefrontSystem.Business.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productsRepo;
        private readonly IGenericRepository<ProductBrand> _productBrandsRepo;
        private readonly IGenericRepository<ProductType> _productTypesRepo;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IGenericRepository<Product> productsRepo,
            IGenericRepository<ProductBrand> productBrandsRepo,
            IGenericRepository<ProductType> productTypesRepo,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _productsRepo = productsRepo;
            _productBrandsRepo = productBrandsRepo;
            _productTypesRepo = productTypesRepo;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<Pagination<ProductToReturnDto>> GetProductsAsync(ProductSpecParams productParams)
        {
            var spec = new ProductsWithTypesAndBrandsSpecification(productParams);
            var countSpec = new ProductsWithFiltersForCountSpecification(productParams);
            var totalItems = await _productsRepo.CountAsync(countSpec);
            var products = await _productsRepo.ListAsync(spec);
            var data = _mapper.Map<IReadOnlyList<ProductToReturnDto>>(products);
            return new Pagination<ProductToReturnDto>(productParams.PageIndex,
                productParams.PageSize, totalItems, data);
        }

        public async Task<ProductToReturnDto> GetProductByIdAsync(int id)
        {
            var spec = new ProductsWithTypesAndBrandsSpecification(id);
            var product = await _productsRepo.GetEntityWithSpec(spec);
            return _mapper.Map<Product, ProductToReturnDto>(product);
        }

        public async Task<Product> Add(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            product.IsActive = true;
            var created = _productsRepo.Add(product);

            await this._unitOfWork.Complete();

            return created;
        }

        public async Task<bool> Update(Product product)
        {
            var existing = await _productsRepo.GetByIdAsync(product.Id);
            if (product == null) return false;

            existing.Name = product.Name;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.PictureUrl = product.PictureUrl;
            existing.ProductTypeId = product.ProductTypeId;
            existing.ProductBrandId = product.ProductBrandId;
            existing.ModifiedAt = DateTime.UtcNow;

            _productsRepo.Update(existing);
            await this._unitOfWork.Complete();

            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var product = await _productsRepo.GetByIdAsync(id);
            if (product == null) return false;

            product.IsActive = false;
            product.ModifiedAt = DateTime.UtcNow;

            _productsRepo.Update(product);
            await this._unitOfWork.Complete();

            return true;
        }

        public async Task<IReadOnlyList<ProductBrand>> GetProductBrands()
        {
            return await _productBrandsRepo.ListAllAsync();
        }

        public async Task<IReadOnlyList<ProductType>> GetProductTypes()
        {
            return await _productTypesRepo.ListAllAsync();
        }
    }
}
