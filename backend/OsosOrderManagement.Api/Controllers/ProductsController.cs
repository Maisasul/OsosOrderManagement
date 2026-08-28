using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OsosOrderManagement.Application.Features.Products.Queries.ListProducts;

namespace OsosOrderManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<ListProductsResponseDto>>> GetProducts(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new ListProductsQuery(),
                cancellationToken
            );
            return Ok(result);
        }
    }
}
