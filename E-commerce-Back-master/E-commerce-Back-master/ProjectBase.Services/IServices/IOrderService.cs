using DataEntity.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ProjectBase.Core.GeneralEnums;

namespace ProjectBase.Services.IServices
{
    public interface IOrderService
    {
        Task<(List<OrderListViewModel> items, int totalCount)> GetFilteredOrdersAsync(OrderFilterParameters parameters);
        Task<OrderListViewModel?> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus);

        ///fetching detailed information for a single order.
        Task<OrderDetailsViewModel?> GetOrderDetailsByIdAsync(int id);
        Task<OrderDetailsViewModel?> CreateOrderAsync(OrderCreateDto dto);

        IAsyncEnumerable<OrderExportDto> GetOrdersForExportAsync(OrderFilterParameters parameters);

    }
}
