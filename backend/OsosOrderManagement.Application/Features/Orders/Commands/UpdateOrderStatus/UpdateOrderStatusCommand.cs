using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Application.Common.Interfaces;
using OsosOrderManagement.Domain.Enums;

namespace OsosOrderManagement.Application.Features.Orders.Commands.UpdateOrderStatus
{
    public record UpdateOrderStatusCommand(
        int OrderId,
        OrderStatus Status
    ) : IRequest;

    public class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
    {
        public UpdateOrderStatusCommandValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0)
                .WithMessage("Order ID must be greater than 0");
        }
    }

    public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly ICurrentUserService _currentUserService;
        public UpdateOrderStatusCommandHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService)
        {
            _dbContext = dbContext;
            _currentUserService = currentUserService;
        }

        public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _dbContext.Orders
                .Include(o => o.LineItems)
                .ThenInclude(li => li.Product)
                .FirstOrDefaultAsync(
                    o => o.Id == request.OrderId
                        && o.PlacedByUserId == _currentUserService.UserId,
                    cancellationToken
                );

            if(order is null)
            {
                throw new KeyNotFoundException("Order not found");
            }

            var isValidTransition = order.Status switch
            {
                OrderStatus.Pending =>
                    request.Status == OrderStatus.Confirmed ||
                    request.Status == OrderStatus.Cancelled,

                OrderStatus.Confirmed =>
                    request.Status == OrderStatus.Shipped ||
                    request.Status == OrderStatus.Cancelled,

                OrderStatus.Shipped =>
                    request.Status == OrderStatus.Delivered,

                OrderStatus.Delivered => false,

                OrderStatus.Cancelled => false,

                _ => false
            };

            if(!isValidTransition)
            {
                throw new InvalidOperationException($"Cannot change order status from {order.Status} to {request.Status}");
            }

            if(request.Status == OrderStatus.Confirmed)
            {
                foreach(var lineItem in order.LineItems)
                {
                    if(lineItem.Product.AvailableStock <  lineItem.Quantity)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product: {lineItem.Product.Name}");
                    }
                }
            }

            if(request.Status == OrderStatus.Confirmed)
            {
                foreach(var lineItem in order.LineItems)
                {
                    if(lineItem.Product.AvailableStock < lineItem.Quantity)
                    {
                        throw new InvalidOperationException($"Insufficient stock for product: {lineItem.Product.Name}");
                    }
                }
            }

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                if(request.Status == OrderStatus.Confirmed)
                {
                    foreach(var lineItem in order.LineItems)
                    {
                        lineItem.Product.AvailableStock -= lineItem.Quantity;
                        lineItem.Product.ReservedStock += lineItem.Quantity;
                    }
                }

                if(request.Status == OrderStatus.Cancelled && order.Status == OrderStatus.Confirmed)
                {
                    foreach(var lineItem in order.LineItems)
                    {
                        lineItem.Product.AvailableStock += lineItem.Quantity;
                        lineItem.Product.ReservedStock -= lineItem.Quantity;
                    }
                }

                order.Status = request.Status;

                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }
}
