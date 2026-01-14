using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBase.Services.Helpers.Parameters
{
    public class ProductFilterParameters : PaginationParameters
    {
        public string? SearchValue { get; set; }
        public int? CategoryId { get; set; }
        public byte? Status { get; set; }
    }
}
