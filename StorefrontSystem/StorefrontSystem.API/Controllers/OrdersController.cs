using Microsoft.AspNetCore.Mvc;
using StorefrontSystem.Business.Interfaces;
using StorefrontSystem.Entity;

namespace StorefrontSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var orders = _orderService.GetAll();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var order = _orderService.GetById(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Order order, [FromQuery] bool paymentSuccess = true)
        {
            if (order == null) return BadRequest();

            var created = _orderService.Create(order, paymentSuccess);

            if (created.Status == Core.OrderStatus.Failed)
            {
                return StatusCode(502, created);
            }

            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
    }
}
