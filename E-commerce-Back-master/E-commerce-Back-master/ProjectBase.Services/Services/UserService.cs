using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.EntityFrameworkCore;
using ProjectBase.Services.IServices;
using static ProjectBase.Core.GeneralEnums;

namespace ProjectBase.Services.Services
{
    public class UserService : IUserService
    {
        private readonly ProjectBaseContext _context;

        public UserService(ProjectBaseContext context)
        {
            _context = context;
        }

        public async Task<(List<UserListItemViewModel> items, int totalCount)> GetFilteredUsersAsync(
            string? keyword, bool? isActive, int page, int size)
        {
            var query = _context.UserProfiles.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                query = query.Where(u => u.Email.Contains(keyword) || u.Username.Contains(keyword));

            if (isActive.HasValue)
                query = query.Where(u => u.Status == (isActive.Value ? 1 : 0));

            var totalCount = await query.CountAsync();

            var users = await query
                .OrderBy(u => u.Username)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            var userIds = users.Select(u => u.Id.ToString()).ToList();

            var ordersCount = await _context.Orders
                .Where(o => userIds.Contains(o.UserId))
                .GroupBy(o => o.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToListAsync();

            var emails = users.Where(u => u.Email != null).Select(u => u.Email!).Distinct().ToList();
            var aspUsers = await _context.AspNetUsers
                .Where(a => a.Email != null && emails.Contains(a.Email!))
                .Select(a => new { a.Email, a.Id })
                .ToListAsync();

            var aspIdByEmail = aspUsers
                .GroupBy(x => x.Email!)
                .ToDictionary(g => g.Key, g => g.First().Id);

            var items = users.Select(u => new UserListItemViewModel
            {
                Id = u.Id.ToString(),
                NameOrEmail = u.Username ?? u.Email ?? "",
                Email = u.Email,
                JoinedAt = u.CreatedOn.Date,
                IsActive = u.Status == 1,
                OrdersCount = ordersCount.FirstOrDefault(x => x.UserId == u.Id.ToString())?.Count ?? 0,
                AspNetUserId = (u.Email != null && aspIdByEmail.TryGetValue(u.Email, out var aspId)) ? aspId : null
            }).ToList();

            return (items, totalCount);
        }

        public async Task<(UserProfileViewModel? user, List<OrderListItemViewModel> orders, int totalOrders)>
            GetUserProfileWithOrdersAsync(string userId, int page, int size)
        {
            var aspUser = await _context.AspNetUsers.FirstOrDefaultAsync(u => u.Id == userId);
            if (aspUser == null)
                return (null, new List<OrderListItemViewModel>(), 0);

            UserProfile? profile = null;
            if (!string.IsNullOrWhiteSpace(aspUser.Email))
            {
                profile = await _context.UserProfiles
                    .FirstOrDefaultAsync(p => p.Email != null && p.Email == aspUser.Email);
            }

            if (profile == null)
                return (null, new List<OrderListItemViewModel>(), 0);

            var userProfileVm = new UserProfileViewModel(profile, aspUser.Id);

            var totalOrders = await _context.Orders.CountAsync(o => o.UserId == userId);

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Skip((page - 1) * size)
                .Take(size)
                .Select(o => new OrderListItemViewModel
                {
                    OrderId = o.Id,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = SafeParseOrderStatus(o.Status),
                    PaymentMethod = SafeParsePaymentMethod(o.PaymentMethod),
                    ItemsCount = o.OrderItems.Count,
                    CustomerEmail = aspUser.Email ?? string.Empty
                })
                .ToListAsync();

            return (userProfileVm, orders, totalOrders);
        }

        public async Task<(UserProfileViewModel? user, List<OrderListItemViewModel> orders, int totalOrders)>
            GetUserProfileWithOrdersAsync(string userId, int page, int size, bool includeItems = false)
        {
            var aspUser = await _context.AspNetUsers.FirstOrDefaultAsync(u => u.Id == userId);
            if (aspUser == null)
                return (null, new List<OrderListItemViewModel>(), 0);

            UserProfile? profileEntity = null;
            if (!string.IsNullOrWhiteSpace(aspUser.Email))
            {
                profileEntity = await _context.UserProfiles
                    .FirstOrDefaultAsync(p => p.Email != null && p.Email == aspUser.Email);
            }

            if (profileEntity == null)
                return (null, new List<OrderListItemViewModel>(), 0);

            var userProfileVm = new UserProfileViewModel(profileEntity, aspUser.Id);

            var totalOrders = await _context.Orders.CountAsync(o => o.UserId == userId);

            var baseQuery = _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate);

            var paged = baseQuery
                .Skip((page - 1) * size)
                .Take(size);

            if (includeItems)
            {
                var ordersWithItems = await paged
                    .Select(o => new OrderWithItemsViewModel
                    {
                        OrderId = o.Id,
                        OrderDate = o.OrderDate,
                        TotalAmount = o.TotalAmount,
                        Status = SafeParseOrderStatus(o.Status),
                        PaymentMethod = SafeParsePaymentMethod(o.PaymentMethod),
                        ItemsCount = o.OrderItems.Count,
                        Items = o.OrderItems.Select(oi => new OrderItemViewModel
                        {
                            ProductId = oi.ProductId,
                            ProductName = oi.Product.Name,
                            Quantity = oi.Quantity,
                            OriginalUnitPrice = oi.Product.OriginalPrice,
                            DiscountedUnitPrice = oi.UnitPrice
                        }).ToList()
                    })
                    .ToListAsync();

                var orders = ordersWithItems.Cast<OrderListItemViewModel>().ToList();
                return (userProfileVm, orders, totalOrders);
            }
            else
            {
                var orders = await paged
                    .Select(o => new OrderListItemViewModel
                    {
                        OrderId = o.Id,
                        OrderDate = o.OrderDate,
                        TotalAmount = o.TotalAmount,
                        Status = SafeParseOrderStatus(o.Status),
                        PaymentMethod = SafeParsePaymentMethod(o.PaymentMethod),
                        ItemsCount = o.OrderItems.Count,
                        CustomerEmail = aspUser.Email ?? string.Empty
                    })
                    .ToListAsync();

                return (userProfileVm, orders, totalOrders);
            }
        }

        public async Task<(List<OrderListViewModel> items, int totalCount)> GetFilteredOrdersAsync(
            OrderFilterParameters parameters)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.CustomerName))
                query = query.Where(o => o.User.UserName.Contains(parameters.CustomerName) ||
                                         o.User.Email.Contains(parameters.CustomerName));

            if (parameters.Status.HasValue)
                query = query.Where(o => o.Status == parameters.Status.ToString());

            if (parameters.PaymentMethod.HasValue)
                query = query.Where(o => o.PaymentMethod == parameters.PaymentMethod.ToString());

            if (parameters.FromDate.HasValue)
                query = query.Where(o => o.OrderDate >= parameters.FromDate.Value);

            if (parameters.ToDate.HasValue)
                query = query.Where(o => o.OrderDate <= parameters.ToDate.Value);

            switch (parameters.SortBy?.ToLower())
            {
                case "totalamount":
                    query = parameters.SortOrder?.ToLower() == "asc"
                        ? query.OrderBy(o => o.TotalAmount)
                        : query.OrderByDescending(o => o.TotalAmount);
                    break;

                default:
                    query = parameters.SortOrder?.ToLower() == "asc"
                        ? query.OrderBy(o => o.OrderDate)
                        : query.OrderByDescending(o => o.OrderDate);
                    break;
            }

            var totalCount = await query.CountAsync();

            var orders = await query
                .Skip((parameters.Page - 1) * parameters.Size)
                .Take(parameters.Size)
                .Select(o => new OrderListViewModel
                {
                    OrderId = o.Id,
                    CustomerEmail = o.User.Email,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = SafeParseOrderStatus(o.Status),
                    PaymentMethod = SafeParsePaymentMethod(o.PaymentMethod),
                    ItemsCount = o.OrderItems.Count
                })
                .ToListAsync();

            return (orders, totalCount);
        }

        private static OrderStatus SafeParseOrderStatus(string status)
            => Enum.TryParse<OrderStatus>(status, true, out var s) ? s : OrderStatus.Pending;

        private static PaymentMethod SafeParsePaymentMethod(string method)
            => Enum.TryParse<PaymentMethod>(method, true, out var m) ? m : PaymentMethod.Cash;
    }
}
