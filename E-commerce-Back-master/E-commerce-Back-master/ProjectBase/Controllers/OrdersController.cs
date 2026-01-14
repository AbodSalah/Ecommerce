using DataEntity.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectBase.Generic;
using System.IO;
using System.Globalization;
using CsvHelper;
using ProjectBase.Services.IServices;
using static ProjectBase.Core.GeneralEnums;

namespace ProjectBase.Controllers;

[Route("api/admin/orders")]
[ApiController]

public class OrdersController : ControllerBase
{
    
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
       
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatus newStatus)
    {
        try
        {
            if (!Enum.IsDefined(typeof(OrderStatus), newStatus))
            {
                return BadRequest(ApiResponse<object>.FailedResponse("Invalid status value provided."));
            }

            var updatedOrder = await _orderService.UpdateOrderStatusAsync(id, newStatus);

            if (updatedOrder == null)
            {
                return NotFound(ApiResponse<object>.FailedResponse("Order not found or invalid status transition."));
            }

            return Ok(ApiResponse<OrderListViewModel>.SuccessResponse(updatedOrder, "Order status updated successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating status for order {OrderId}", id);
            return StatusCode(500, ApiResponse<object>.FailedResponse("An error occurred while updating the order status."));
        }
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetFilteredOrders([FromQuery] OrderFilterParameters parameters)
    {
        try
        {
            var (items, totalCount) = await _orderService.GetFilteredOrdersAsync(parameters);
            var totalPages = (int)Math.Ceiling(totalCount / (double)parameters.Size);

            _logger.LogInformation("Filtered orders retrieved. Page {Page} of {TotalPages}", parameters.Page, totalPages);

            return Ok(new
            {
                totalItems = totalCount,
                totalPages,
                currentPage = parameters.Page,
                items
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving filtered orders");
            return StatusCode(500, ApiResponse<object>.FailedResponse("Failed to retrieve orders"));
        }
    }

    ///get the full details of a single order by its ID.
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetOrderDetailsById(int id)
    {
        try
        {
            var orderDetails = await _orderService.GetOrderDetailsByIdAsync(id);
            if (orderDetails == null)
            {
                return NotFound(ApiResponse<object>.FailedResponse("Order not found"));
            }
            return Ok(ApiResponse<OrderDetailsViewModel>.SuccessResponse(orderDetails, "Order details fetched successfully."));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred while fetching details for Order ID {OrderId}.", id);
            return StatusCode(500, ApiResponse<object>.FailedResponse("An internal server error occurred."));
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto dto)
    {
        try
        {
            var order = await _orderService.CreateOrderAsync(dto);
            return Ok(ApiResponse<OrderDetailsViewModel>.SuccessResponse(order!, "Order created successfully."));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Bad request when creating order");
            return BadRequest(ApiResponse<object>.FailedResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating new order");
            return StatusCode(500, ApiResponse<object>.FailedResponse("An error occurred while creating the order."));
        }
    }



    [HttpGet("export")]
    [Authorize(Roles = "Admin")]
    public async Task ExportOrders([FromQuery] OrderFilterParameters parameters)
    {
        try
        {
            _logger.LogInformation("Starting orders export process with filters: {@Filters}", parameters);

            var ordersStream = _orderService.GetOrdersForExportAsync(parameters);

            var fileName = $"Orders-{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss}.csv";
            Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");
            Response.ContentType = "text/csv";

            await using var writer = new StreamWriter(Response.Body);
            await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csv.WriteHeader<OrderExportDto>();
            await csv.NextRecordAsync();

            int recordCount = 0;
            await foreach (var order in ordersStream)
            {
                csv.WriteRecord(order);
                await csv.NextRecordAsync();
                recordCount++;
            }

            _logger.LogInformation("Successfully exported {Count} order records.", recordCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred during the order export process.");
        }
    }
}
