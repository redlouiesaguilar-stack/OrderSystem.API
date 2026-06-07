using Microsoft.AspNetCore.Mvc;
using OrderSystem.API.Models;
using OrderSystem.API.Services;

namespace OrderSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class OrdersController : ControllerBase
    {
        private readonly orderappservice _orderService;

        public OrdersController(orderappservice orderService)
        {
            _orderService = orderService;
        }

        
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            try
            {
                var orders = _orderService.GetAll();
                return Ok(orders);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"DATABASE ERROR: {ex.Message}");
            }
        }

        
        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.Name))
            {
                return BadRequest("Item Name is required.");
            }

            try
            {
                _orderService.Add(order);
                return StatusCode(201, order);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"DATABASE ERROR: {ex.Message}");
            }
        }

        
        [HttpPut("{id:int}")] 
        public IActionResult UpdateOrderStatus([FromRoute] int id, [FromBody] string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return BadRequest("New status value is required.");
            }

            try
            {
                bool result = _orderService.UpdateStatus(id, newStatus);
                if (!result)
                {
                    return NotFound($"Order with ID {id} was not found.");
                }
                return NoContent();
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"DATABASE ERROR: {ex.Message}");
            }
        }

       
        [HttpDelete("{id:int}")] 
        public IActionResult DeleteOrder([FromRoute] int id)
        {
            try
            {
                bool result = _orderService.Delete(id);
                if (!result)
                {
                    return NotFound($"Order with ID {id} was not found.");
                }
                return NoContent(); 
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"DATABASE ERROR: {ex.Message}");
            }
        }
    }
}