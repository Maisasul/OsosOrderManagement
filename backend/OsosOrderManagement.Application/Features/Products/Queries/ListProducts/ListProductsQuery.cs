using MediatR;
using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OsosOrderManagement.Application.Features.Products.Queries.ListProducts
{
    public record ListProductsQuery : IRequest<List<ListProductsResponseDto>>;

    public record ListProductsResponseDto(
        int Id,
        string Name,
        decimal UnitPrice,
        int AvailableStock,
        int ReservedStock
    );

    public class ListProductsQueryHandler : IRequestHandler<ListProductsQuery, List<ListProductsResponseDto>>
    {
        private readonly IApplicationDbContext _dbContext;
        public ListProductsQueryHandler(IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<ListProductsResponseDto>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Products
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .Select(p => new ListProductsResponseDto(
                    p.Id,
                    p.Name,
                    p.UnitPrice,
                    p.AvailableStock,
                    p.ReservedStock
                ))
                .ToListAsync(cancellationToken);
        }
    }
}
