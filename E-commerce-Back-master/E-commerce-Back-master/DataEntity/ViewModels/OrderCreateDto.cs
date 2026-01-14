using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ProjectBase.Core.GeneralEnums;

namespace DataEntity.ViewModels
{
    public class OrderCreateDto
    {
        public string UserId { get; set; } = null!;
        public PaymentMethod PaymentMethod { get; set; }
        public ShippingMethod ShippingMethod { get; set; }
        public string? ShippingAddress { get; set; }
        public List<OrderCreateItemDto> Items { get; set; } = new();
    }
}
