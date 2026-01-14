using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{

    public sealed class UpdateStockStatusRequestDTO
    {
        [JsonPropertyName("is_out_of_stock")]
        public bool IsOutOfStock { get; set; }
    }
}
