using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{
    public class UpdateCategoryViewModel
    {
        public string Name { get; set; }
        public string Image { get; set; }
        public int? ParentId { get; set; }
        public bool Status { get; set; }
    }
}
