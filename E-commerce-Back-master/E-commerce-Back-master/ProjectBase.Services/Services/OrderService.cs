using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectBase.Services.IServices;
using static ProjectBase.Core.GeneralEnums;

namespace ProjectBase.Services.Services
{
    public class OrderService : IOrderService
    {
        private readonly ProjectBaseContext _context;
        private readonly ILogger<OrderService> _logger;
        private readonly IEmailService _emailService;
        private readonly IPromotionPricingService _promotionPricing;

        public OrderService(
            ProjectBaseContext context,
            ILogger<OrderService> logger,
            IEmailService emailService,
            IPromotionPricingService promotionPricing
        )
        {
            _context = context;
            _logger = logger;
            _emailService = emailService;
            _promotionPricing = promotionPricing;
        }

        public async Task<OrderListViewModel?> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
            {
                _logger.LogWarning("Order not found for ID {OrderId}", orderId);
                return null;
            }

            var currentStatus = Enum.Parse<OrderStatus>(order.Status, true);

            if (!IsValidStatusTransition(currentStatus, newStatus))
            {
                _logger.LogWarning("Invalid status transition from {Current} to {New} for Order {OrderId}", currentStatus, newStatus, orderId);
                return null;
            }

            order.Status = newStatus.ToString();
            _context.Orders.Update(order);

            try
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Order {OrderId} status updated to {NewStatus}", orderId, newStatus);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB error while updating order {OrderId} status", orderId);
                return null;
            }

            try
            {
                var subject = $"Order #{order.Id} Status Update";
                var body = $@"
<p>Hello {order.User.UserName},</p>
<p>Your order <strong>#{order.Id}</strong> status has been updated to: <strong>{newStatus}</strong>.</p>
<p>Thank you for choosing Ghadeer Future E-Commerce.</p>";
                await _emailService.SendEmailAsync(order.User.Email, subject, body);
                _logger.LogInformation("Notification email sent to {Email}", order.User.Email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email for order status update");
            }

            return new OrderListViewModel
            {
                OrderId = order.Id,
                CustomerName = order.User.UserName,
                CustomerEmail = order.User.Email,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = newStatus,
                PaymentMethod = Enum.Parse<PaymentMethod>(order.PaymentMethod, true),
                ItemsCount = order.OrderItems.Count
            };
        }

        private bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus newStatus) =>
            currentStatus switch
            {
                OrderStatus.Pending => newStatus == OrderStatus.Confirmed || newStatus == OrderStatus.Cancelled || newStatus == OrderStatus.Failed,
                OrderStatus.Confirmed => newStatus == OrderStatus.Processing || newStatus == OrderStatus.Cancelled || newStatus == OrderStatus.Failed,
                OrderStatus.Processing => newStatus == OrderStatus.Shipped || newStatus == OrderStatus.Cancelled || newStatus == OrderStatus.Failed,
                OrderStatus.Shipped => newStatus == OrderStatus.Delivered || newStatus == OrderStatus.Failed,
                OrderStatus.Delivered => false,
                OrderStatus.Cancelled => false,
                OrderStatus.Failed => false,
                _ => false
            };

        public async Task<(List<OrderListViewModel> items, int totalCount)> GetFilteredOrdersAsync(OrderFilterParameters parameters)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.CustomerName))
                query = query.Where(o => o.User.UserName.Contains(parameters.CustomerName) || o.User.Email.Contains(parameters.CustomerName));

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
                    query = parameters.SortOrder?.ToLower() == "asc" ? query.OrderBy(o => o.TotalAmount) : query.OrderByDescending(o => o.TotalAmount);
                    break;
                default:
                    query = parameters.SortOrder?.ToLower() == "asc" ? query.OrderBy(o => o.OrderDate) : query.OrderByDescending(o => o.OrderDate);
                    break;
            }

            var totalCount = await query.CountAsync();

            var orders = await query
                .Skip((parameters.Page - 1) * parameters.Size)
                .Take(parameters.Size)
                .Select(o => new OrderListViewModel
                {
                    OrderId = o.Id,
                    CustomerName = o.User.UserName,
                    CustomerEmail = o.User.Email,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = Enum.Parse<OrderStatus>(o.Status, true),
                    PaymentMethod = Enum.Parse<PaymentMethod>(o.PaymentMethod, true),
                    ItemsCount = o.OrderItems.Count
                })
                .ToListAsync();

            return (orders, totalCount);
        }

        public async Task<OrderDetailsViewModel?> GetOrderDetailsByIdAsync(int id)
        {
            _logger.LogInformation("Fetching full details for Order ID: {OrderId}", id);
            var orderFromDb = await _context.Orders
                .Where(o => o.Id == id)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (orderFromDb == null)
            {
                _logger.LogWarning("Order with ID {OrderId} not found for details view.", id);
                return null;
            }

            var itemsVm = orderFromDb.OrderItems.Select(item => new OrderItemViewModel
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                OriginalUnitPrice = item.Product.OriginalPrice, // قبل الخصم
                DiscountedUnitPrice = item.UnitPrice             
            }).ToList();

            var viewModel = new OrderDetailsViewModel
            {
                Id = orderFromDb.Id,
                OrderDate = orderFromDb.OrderDate,
                TotalAmount = orderFromDb.TotalAmount,
                Status = orderFromDb.Status,
                PaymentMethod = orderFromDb.PaymentMethod,
                ShippingMethod = orderFromDb.ShippingMethod,
                ShippingAddress = orderFromDb.ShippingAddress,
                Customer = new CustomerInfoViewModel
                {
                    UserId = orderFromDb.User.Id,
                    UserName = orderFromDb.User.UserName,
                    Email = orderFromDb.User.Email
                },
                Items = itemsVm
            };

            _logger.LogInformation("Successfully fetched details for Order ID: {OrderId}", id);
            return viewModel;
        }

        public async Task<OrderDetailsViewModel?> CreateOrderAsync(OrderCreateDto dto)
        {
             
            var user = await _context.AspNetUsers
                           .Where(u => u.Id == dto.UserId)
                           .Select(u => new { u.Id, u.UserName, u.Email })
                           .FirstOrDefaultAsync();
            if (user == null)
                throw new InvalidOperationException($"Invalid userId '{dto.UserId}' (not found on server).");

            
            var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();

            var products = await _context.Products
                .Include(p => p.Promotion)
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            var missing = productIds.Except(products.Keys).ToList();
            if (missing.Any())
                throw new InvalidOperationException($"Invalid productIds: {string.Join(",", missing)} (not found on server).");

          
            decimal totalAmount = 0m;
            var orderItems = new List<OrderItem>();
            var itemsVm = new List<OrderItemViewModel>();
            var now = DateTime.UtcNow;

            foreach (var item in dto.Items)
            {
                var product = products[item.ProductId];

                var original = product.OriginalPrice;
                var discounted = _promotionPricing.GetDiscountedUnitPrice(product, now);

                totalAmount += discounted * item.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = discounted
                });

                itemsVm.Add(new OrderItemViewModel
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    OriginalUnitPrice = original,
                    DiscountedUnitPrice = discounted
                });
            }

            var order = new Order
            {
                UserId = dto.UserId,
                OrderDate = now,
                TotalAmount = Math.Round(totalAmount, 2, MidpointRounding.AwayFromZero),
                Status = OrderStatus.Pending.ToString(),
                PaymentMethod = dto.PaymentMethod.ToString(),
                ShippingMethod = dto.ShippingMethod.ToString(),
                ShippingAddress = dto.ShippingAddress,
                OrderItems = orderItems
            };

            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Failed to create order. Inner: {Inner}", ex.InnerException?.Message);
                throw new InvalidOperationException("Database constraint failed while creating order (check userId/productIds or column types).");
            }

            return new OrderDetailsViewModel
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                PaymentMethod = order.PaymentMethod,
                ShippingMethod = order.ShippingMethod,
                ShippingAddress = order.ShippingAddress,
                Customer = new CustomerInfoViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Email = user.Email
                },
                Items = itemsVm
            };
        }

        public IAsyncEnumerable<OrderExportDto> GetOrdersForExportAsync(OrderFilterParameters parameters)
        {
            var query = _context.Orders
                .Include(o => o.User)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.CustomerName))
                query = query.Where(o => o.User.UserName.Contains(parameters.CustomerName) || o.User.Email.Contains(parameters.CustomerName));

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
                    query = parameters.SortOrder?.ToLower() == "asc" ? query.OrderBy(o => o.TotalAmount) : query.OrderByDescending(o => o.TotalAmount);
                    break;
                default: 
                    query = parameters.SortOrder?.ToLower() == "asc" ? query.OrderBy(o => o.OrderDate) : query.OrderByDescending(o => o.OrderDate);
                    break;
            }

            return query
                .AsNoTracking() 
                .Select(o => new OrderExportDto
                {
                    OrderId = o.Id,
                    CustomerName = o.User.UserName,
                    CustomerEmail = o.User.Email,
                    OrderDate = o.OrderDate,
                    TotalAmount = o.TotalAmount,
                    Status = Enum.Parse<OrderStatus>(o.Status, true),
                    PaymentMethod = Enum.Parse<PaymentMethod>(o.PaymentMethod, true)
                })
                .AsAsyncEnumerable(); 
        }

    }
}
