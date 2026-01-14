using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{
    public class FlatProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal OriginalPrice { get; set; }
        public int SalePercentage { get; set; }
        public byte Status { get; set; }
        public string Image { get; set; }

        public BrandViewModel Brand { get; set; }
        public List<CategoryViewModel> Categories { get; set; }
    }
}
