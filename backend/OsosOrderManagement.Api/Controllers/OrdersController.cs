using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OsosOrderManagement.Application.Features.Orders.Commands.CreateOrder;
using OsosOrderManagement.Application.Features.Orders.Commands.UpdateOrderStatus;
using OsosOrderManagement.Application.Features.Orders.Queries.GetOrder;
using OsosOrderManagement.Application.Features.Orders.Queries.ListOrders;
using OsosOrderManagement.Domain.Enums;

namespace OsosOrderManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        public record UpdateOrderStatusRequest(OrderStatus Status);
        private readonly IMediator _mediator;
        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<CreateOrderResponseDto>>  Create(CreateOrderCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id}/status")]
        [Authorize]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest request)
        {
            await _mediator.Send(new UpdateOrderStatusCommand(id, request.Status));

            return NoContent();
        }

        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<GetOrderResponseDto>> GetOrder(int id)
        {
            var result = await _mediator.Send(new GetOrderQuery(id));
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<ListOrdersResponseDto>>> GetOrders([FromQuery] string? search)
        {
            var result = await _mediator.Send(
                new ListOrdersQuery(search));

            return Ok(result);
        }
    }
}
