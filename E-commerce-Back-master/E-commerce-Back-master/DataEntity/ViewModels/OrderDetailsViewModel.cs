using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{
    public class OrderDetailsViewModel
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = null!;
        public string PaymentMethod { get; set; } = null!;
        public string ShippingMethod { get; set; } = null!;
        public string? ShippingAddress { get; set; }
        public CustomerInfoViewModel Customer { get; set; } = new();
        public List<OrderItemViewModel> Items { get; set; } = new();
    }
    public class CustomerInfoViewModel
    {
        public string UserId { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
    public class OrderItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public int Quantity { get; set; }

        // Prices
        public decimal OriginalUnitPrice { get; set; }     // before discounts
        public decimal DiscountedUnitPrice { get; set; }   // after promotion
        public decimal UnitPrice => DiscountedUnitPrice;   // backward-compat
    }
}