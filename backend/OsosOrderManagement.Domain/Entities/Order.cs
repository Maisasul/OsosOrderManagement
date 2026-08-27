using OsosOrderManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace OsosOrderManagement.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public int PlacedByUserId { get; set; }
        public User PlacedByUser { get; set; } = null!;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal SubTotal { get; set; }
        public decimal DiscountTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<OrderLineItem> LineItems { get; set; } = new List<OrderLineItem>();
    }
}
