using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{
    public class OrderWithItemsViewModel : OrderListItemViewModel
    {
        public List<OrderItemViewModel> Items { get; set; } = new();
    }
}
