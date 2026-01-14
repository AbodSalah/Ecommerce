using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ProjectBase.Core.GeneralEnums;

namespace DataEntity.ViewModels
{
    public class OrderExportDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } 
        public string CustomerEmail { get; set; } 
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentMethod PaymentMethod { get; set; } 
    }
}