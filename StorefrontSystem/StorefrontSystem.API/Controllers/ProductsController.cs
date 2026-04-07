using Microsoft.AspNetCore.Mvc;
using StorefrontSystem.API.Exceptions;
using StorefrontSystem.Business.Dtos;
using StorefrontSystem.Business.Interfaces;
using StorefrontSystem.Data.Specifications;
using StorefrontSystem.Entity;
using StorefrontSystem.Business.Helpers;
using Microsoft.AspNetCore.Authorization;

namespace StorefrontSystem.API.Controllers
{
    public class ProductsController : BaseApiController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<Pagination<ProductToReturnDto>>> GetProducts(
            [FromQuery] ProductSpecParams productParams)
        {
            var result = await _productService.GetProductsAsync(productParams);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductToReturnDto>> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null) return NotFound(new ApiResponse(404));
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddAsync([FromBody] Product product)
        {
            if (product == null) return BadRequest();

            var created = await _productService.Add(product);
            if(created == null) return StatusCode(500, new ApiResponse(500));

            return CreatedAtAction(nameof(GetProductById), new { id = created.Id }, created);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] Product product)
        {
            if (product == null) return BadRequest();

            var updated = await _productService.Update(product);
            if (!updated) return StatusCode(500, new ApiResponse(500));

            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.Delete(id);
            if (!deleted) return StatusCode(500, new ApiResponse(500));

            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetProductBrands()
        {
            return Ok(await _productService.GetProductBrands());
        }

        [AllowAnonymous]
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<ProductBrand>>> GetProductTypes()
        {
            return Ok(await _productService.GetProductTypes());
        }
    }
}
