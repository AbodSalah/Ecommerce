// File: DataEntity/ViewModels/SalesFilterParameters.cs

using System;

namespace DataEntity.ViewModels
{
    public class SalesFilterParameters
    {
        public string GroupBy { get; set; } = "daily";

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int? CategoryId { get; set; }
        public int? ProductId { get; set; }
    }
}