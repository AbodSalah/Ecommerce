using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{
    public class SalesReportViewModel
    {
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public decimal TotalSalesInRange { get; set; }
        public int TotalOrdersInRange { get; set; }
        public List<SalesReportItem> ReportData { get; set; } = new List<SalesReportItem>();
    }

    public class SalesReportItem
    {
        public string GroupingValue { get; set; }

        public decimal TotalSales { get; set; }
        public int NumberOfOrders { get; set; }
    }
}
