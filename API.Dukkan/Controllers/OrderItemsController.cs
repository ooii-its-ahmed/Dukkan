
using Application.Dukkan2.Dtos;
using Application.Dukkan2.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Dukkan.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemsService _orderItemsService;

        public OrderItemsController(IOrderItemsService orderItemsService)
        {
            _orderItemsService = orderItemsService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderItemsDto>>> GetAll()
        {
            var orderItems = await _orderItemsService.GetAllAsync();
            return Ok(orderItems);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItemsDto>> GetById(int id)
        {
            var orderItems = await _orderItemsService.GetByIdAsync(id);
            return orderItems is null ? NotFound() : Ok(orderItems);
        }

        [HttpPost]
        public async Task<ActionResult<OrderItemsDto>> Create(CreateOrderItemsDto dto)
        {
            var orderItems = await _orderItemsService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = orderItems.id }, orderItems);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateOrderItemsDto dto)
        {
            var result = await _orderItemsService.UpdateAsync(id, dto);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _orderItemsService.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
