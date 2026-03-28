using Microsoft.AspNetCore.Mvc;
using StorefrontSystem.Business.Interfaces;
using StorefrontSystem.Entity;

namespace StorefrontSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _productService.GetAll();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _productService.GetById(id);

            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Product product)
        {
            if (product == null) return BadRequest();

            var created = _productService.Add(product);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromBody] Product product)
        {
            if (product == null) return BadRequest();

            var updated = _productService.Update(product);
            if (!updated) return StatusCode(500, "Failed to update the product.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _productService.Delete(id);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
