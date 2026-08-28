using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Application.Common.Interfaces;
using OsosOrderManagement.Domain.Entities;
using OsosOrderManagement.Domain.Enums;

namespace OsosOrderManagement.Application.Features.Orders.Commands.CreateOrder
{
    public record CreateOrderCommand
    (
        List<CreateOrderItemDto> Items
    ) : IRequest<CreateOrderResponseDto>;

    public record CreateOrderItemDto(int ProductId, int Quantity);

    public record CreateOrderResponseDto
    (
        int Id,
        string OrderNumber,
        decimal SubTotal,
        decimal DiscountTotal,
        decimal GrandTotal
    );

    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.Items)
                .NotEmpty()
                .WithMessage("Order must contain at least one item");

            RuleForEach(x => x.Items)
                .ChildRules(items =>
                {
                    items.RuleFor(x => x.ProductId)
                        .GreaterThan(0)
                        .WithMessage("Product ID must be grater than 0");

                    items.RuleFor(x => x.Quantity)
                        .GreaterThan(0)
                        .WithMessage("Quantity must be grater than 0");
                });
        }
    }

    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, CreateOrderResponseDto>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;

        //constructor
        public CreateOrderCommandHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
        {
            _dbContext = dbContext;
            _currentUserService = currentUserService;
        }

        public async Task<CreateOrderResponseDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var productIds = request.Items
                .Select(x => x.ProductId)
                .ToList();

            var products = await _dbContext.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync(cancellationToken);

            //فنستخدم Distinct() حتى نقارن عدد المنتجات المختلفة
            if (products.Count != productIds.Distinct().Count())
            {
                throw new KeyNotFoundException("One or more products not found");
            }

            //order 
            var order = new Order
            {
                OrderNumber = $"ORD-{Guid.NewGuid():N}",
                PlacedByUserId = _currentUserService.UserId,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            foreach(var item in request.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);

                if(product.AvailableStock < item.Quantity)
                {
                    throw new InvalidOperationException($"Insufficient stock for product: {product.Name}");
                }

                var unitPrice = product.UnitPrice;

                var lineSubTotal = unitPrice * item.Quantity;

                var lineDiscount = item.Quantity >= 10
                    ? lineSubTotal * 0.10m
                    : 0m;

                var lineTotal = lineSubTotal - lineDiscount;

                var lineItem = new OrderLineItem
                {
                    ProductId = product.Id,
                    UnitPrice = unitPrice,
                    Quantity = item.Quantity,
                    LineDiscount = lineDiscount,
                    LineTotal = lineTotal
                };

                order.LineItems.Add(lineItem);

                product.AvailableStock -= item.Quantity;
                product.ReservedStock += item.Quantity;
            }

            order.SubTotal = order.LineItems.Sum(x => x.UnitPrice * x.Quantity);
            order.DiscountTotal = order.LineItems.Sum(x => x.LineDiscount);
            order.GrandTotal = order.SubTotal - order.DiscountTotal;

            _dbContext.Orders.Add(order);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new CreateOrderResponseDto(
                order.Id,
                order.OrderNumber,
                order.SubTotal,
                order.DiscountTotal,
                order.GrandTotal
            );
        }

    }
}
