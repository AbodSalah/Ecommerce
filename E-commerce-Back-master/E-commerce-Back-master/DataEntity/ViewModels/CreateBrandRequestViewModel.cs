using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ProjectBase.Core.GeneralEnums;

namespace DataEntity.ViewModels
{
    public class CreateBrandRequestViewModel
    {
        public string Name { get; set; }
        public string Logo { get; set; }
        public StatusEnum Status { get; set; }
    }
}
