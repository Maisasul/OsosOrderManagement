using MediatR;
using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Application.Common.Interfaces;

namespace OsosOrderManagement.Application.Features.Orders.Queries.ListOrders
{
    public record ListOrdersQuery(string? Search) : IRequest<List<ListOrdersResponseDto>>;

    public record ListOrdersResponseDto
    (
        int Id,
        string OrderNumber,
        string Status,
        decimal SubTotal,
        decimal DiscountTotal,
        decimal GrandTotal,
        DateTime CreatedAt
    );

    public class ListOrdersQueryHandler : IRequestHandler<ListOrdersQuery, List<ListOrdersResponseDto>>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        public ListOrdersQueryHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
        {
            _dbContext = dbContext;
            _currentUserService = currentUserService;
        }

        public async Task<List<ListOrdersResponseDto>> Handle(ListOrdersQuery request, CancellationToken cancellationToken)
        {
            var query = _dbContext.Orders
                .AsNoTracking()
                .Where(o => o.PlacedByUserId == _currentUserService.UserId);

            if(!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();

                query = query.Where(o =>
                    o.OrderNumber.Contains(search) ||
                    o.LineItems.Any(li =>
                        li.Product.Name.Contains(search)
                    )
                );
            }

            return await query
                .OrderByDescending(o => o.CreatedAt)
                .Select(o => new ListOrdersResponseDto(
                    o.Id,
                    o.OrderNumber,
                    o.Status.ToString(),
                    o.SubTotal,
                    o.DiscountTotal,
                    o.GrandTotal,
                    o.CreatedAt
                 ))
                .ToListAsync(cancellationToken);  
        }
    }
}
