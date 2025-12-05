using E_Commerce.API.Base;
using E_Commerce.Core.Features.Order.Command.Model;
using E_Commerce.Core.Features.Order.Query.Model;
using E_Commerce.Data.AppMetaData;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [ApiController]
    public class OrderController : AppControllerBase
    {
        [HttpPost(Router.OrderRouting.Add)]
        public async Task<IActionResult> AddCategory([FromBody] AddOrderCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
        [HttpGet(Router.OrderRouting.GetOrderById)]
        public async Task<IActionResult> GetOrderById(int Id)
        {
            var result = await _mediator.Send(new GetOrderByIdQuery(Id));
            return NewResult(result);
        }
        [HttpPut(Router.OrderRouting.UpdateStatus)]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateOrderStatusCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
        [HttpPut(Router.OrderRouting.Cancel)]
        public async Task<IActionResult> Cancel([FromBody] CancelOrderCommand command)
        {
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
        [HttpGet(Router.OrderRouting.GetAll)]
        public async Task<IActionResult> GetOrdersForAdmin(
    [FromQuery] GetOrderPaginatedListQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        [HttpGet(Router.OrderRouting.GetOrderByCustomerId)]
        public async Task<IActionResult> GetOrdersByCustomerId(int customerId)
        {
            var query = new GetOrdersByCustomerIdQuery(customerId);
            var response = await _mediator.Send(query);

            return Ok(response.Data);
        }
        [HttpPost(Router.OrderRouting.ConfirmOrder)]
        public async Task<ActionResult> ConfirmOrder(int orderId)
        {
            var command = new ConfirmOrderCommand { OrderId = orderId };
            var result = await _mediator.Send(command);
            return NewResult(result);
        }
    }
}
