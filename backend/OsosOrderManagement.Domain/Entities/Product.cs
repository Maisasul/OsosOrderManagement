using System;
using System.Collections.Generic;
using System.Text;

namespace OsosOrderManagement.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; } 
        public int AvailableStock { get; set; }
        public int ReservedStock { get; set; }
    }
}
