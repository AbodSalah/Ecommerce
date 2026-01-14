using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.EntityFrameworkCore;
using ProjectBase.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectBase.Services.Services
{
    public class ReportService : IReportService
    {
        private readonly ProjectBaseContext _context;

        public ReportService(ProjectBaseContext context)
        {
            _context = context;
        }

        public async Task<SalesReportViewModel> GetSalesReportAsync(SalesFilterParameters filters)
        {
            var query = _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                    .ThenInclude(p => p.Category)
                .AsQueryable();

            if (filters.StartDate.HasValue)
            {
                query = query.Where(oi => oi.Order.OrderDate >= filters.StartDate.Value.Date);
            }
            if (filters.EndDate.HasValue)
            {
                query = query.Where(oi => oi.Order.OrderDate < filters.EndDate.Value.Date.AddDays(1));
            }
            if (filters.ProductId.HasValue)
            {
                query = query.Where(oi => oi.ProductId == filters.ProductId.Value);
            }
            if (filters.CategoryId.HasValue)
            {
                query = query.Where(oi => oi.Product.CategoryId == filters.CategoryId.Value);
            }


            if (filters.GroupBy.ToLower().Trim() == "weekly")
            {
                var dailyResults = await query
                    .GroupBy(oi => oi.Order.OrderDate.Date)
                    .Select(g => new
                    {
                        Date = g.Key,
                        DailySales = g.Sum(oi => oi.Quantity * oi.UnitPrice),
                        DailyOrders = g.Select(oi => oi.OrderId).Distinct().Count()
                    })
                    .ToListAsync();

                var weeklyReportData = dailyResults
                    .GroupBy(daily => daily.Date.AddDays(-(int)daily.Date.DayOfWeek))
                    .Select(weeklyGroup => new SalesReportItem
                    {
                        GroupingValue = weeklyGroup.Key.ToString("yyyy-MM-dd"),
                        TotalSales = weeklyGroup.Sum(d => d.DailySales),
                        NumberOfOrders = weeklyGroup.Sum(d => d.DailyOrders)
                    })
                    .OrderBy(item => item.GroupingValue)
                    .ToList();

                return new SalesReportViewModel
                {
                    TotalSalesInRange = weeklyReportData.Sum(item => item.TotalSales),
                    TotalOrdersInRange = weeklyReportData.Sum(item => item.NumberOfOrders),
                    ReportData = weeklyReportData
                };
            }

            IQueryable<SalesReportItem> groupedQuery;

            switch (filters.GroupBy.ToLower().Trim())
            {
                case "monthly":
                    groupedQuery = query
                        .GroupBy(oi => new { oi.Order.OrderDate.Year, oi.Order.OrderDate.Month })
                        .Select(g => new SalesReportItem
                        {
                            GroupingValue = $"{g.Key.Year}-{g.Key.Month:D2}",
                            TotalSales = g.Sum(oi => oi.Quantity * oi.UnitPrice),
                            NumberOfOrders = g.Select(oi => oi.OrderId).Distinct().Count()
                        });
                    break;

                case "bycategory":
                    groupedQuery = query
                        .GroupBy(oi => oi.Product.Category.Name ?? "Uncategorized")
                        .Select(g => new SalesReportItem
                        {
                            GroupingValue = g.Key,
                            TotalSales = g.Sum(oi => oi.Quantity * oi.UnitPrice),
                            NumberOfOrders = g.Select(oi => oi.OrderId).Distinct().Count()
                        });
                    break;

                case "daily":
                default:
                    groupedQuery = query
                        .GroupBy(oi => oi.Order.OrderDate.Date)
                        .Select(g => new SalesReportItem
                        {
                            GroupingValue = g.Key.ToString("yyyy-MM-dd"),
                            TotalSales = g.Sum(oi => oi.Quantity * oi.UnitPrice),
                            NumberOfOrders = g.Select(oi => oi.OrderId).Distinct().Count()
                        });
                    break;
            }

            var reportData = await groupedQuery
                .AsNoTracking()
                .OrderBy(item => item.GroupingValue)
                .ToListAsync();

            var viewModel = new SalesReportViewModel
            {
                TotalSalesInRange = reportData.Sum(item => item.TotalSales),
                TotalOrdersInRange = reportData.Sum(item => item.NumberOfOrders),
                ReportData = reportData
            };

            return viewModel;
        }
    }
}