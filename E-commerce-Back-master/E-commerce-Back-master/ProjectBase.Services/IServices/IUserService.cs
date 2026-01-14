using DataEntity.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBase.Services.IServices
{
    public interface IUserService
    {
        Task<(List<UserListItemViewModel> items, int totalCount)> GetFilteredUsersAsync(string? keyword, bool? isActive, int page, int size);
      
        Task<(UserProfileViewModel? user, List<OrderListItemViewModel> orders, int totalOrders)> GetUserProfileWithOrdersAsync(string userId, int page, int size);

        Task<(List<OrderListViewModel> items, int totalCount)> GetFilteredOrdersAsync(OrderFilterParameters parameters);
        Task<(UserProfileViewModel? user, List<OrderListItemViewModel> orders, int totalOrders)> GetUserProfileWithOrdersAsync(string userId, int page, int size, bool includeItems = false);
   
    }
}
