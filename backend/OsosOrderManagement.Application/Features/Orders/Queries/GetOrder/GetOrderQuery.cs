using MediatR;
using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Application.Common.Interfaces;

namespace OsosOrderManagement.Application.Features.Orders.Queries.GetOrder
{
    public record GetOrderQuery(int OrderId) : IRequest<GetOrderResponseDto>;
    public record GetOrderResponseDto
    (
        int Id,
        string OrderNumber,
        string Status,
        decimal SubTotal,
        decimal DiscountTotal,
        decimal GrandTotal,
        DateTime CreatedAt,
        List<GetOrderLineItemDto> Items
    );

    public record GetOrderLineItemDto
    (
        int ProductId,
        string ProductName,
        decimal UnitPrice,
        int Quantity,
        decimal LineDiscount,
        decimal LineTotal
    );

    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, GetOrderResponseDto>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;

        public GetOrderQueryHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
        {
            _dbContext = dbContext;
            _currentUserService = currentUserService;
        }

        public async Task<GetOrderResponseDto> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            var order = await _dbContext.Orders
                .Include(o => o.LineItems)
                .ThenInclude(li => li.Product)
                .FirstOrDefaultAsync(
                    o => o.Id == request.OrderId &&
                        o.PlacedByUserId == _currentUserService.UserId,
                    cancellationToken
                );

            if(order is null)
            {
                throw new KeyNotFoundException("Order not found");
            }

            return new GetOrderResponseDto
            (
                order.Id,
                order.OrderNumber,
                order.Status.ToString(),
                order.SubTotal,
                order.DiscountTotal,
                order.GrandTotal,
                order.CreatedAt,
                order.LineItems.Select(item =>
                    new GetOrderLineItemDto
                    (
                        item.ProductId,
                        item.Product.Name,
                        item.UnitPrice,
                        item.Quantity,
                        item.LineDiscount,
                        item.LineTotal
                    )
                ).ToList()
            );
        }
    }
}
