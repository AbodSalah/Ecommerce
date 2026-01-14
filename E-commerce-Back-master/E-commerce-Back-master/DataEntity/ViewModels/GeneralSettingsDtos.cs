using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntity.ViewModels
{
    public class GeneralSettingsResponse
    {
        public string StoreName { get; set; } = "";
        public string Currency { get; set; } = "USD";
        public string Timezone { get; set; } = "UTC";
        public string? Slogan { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public string? LogoUrl { get; set; } 
        public bool IsMaintenanceMode { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? SupportEmail { get; set; }
        public string? SupportPhone { get; set; }
    }

    
    public class UpdateGeneralSettingsRequest
    {
        public string StoreName { get; set; } = "";
        public string Currency { get; set; } = "USD";
        public string Timezone { get; set; } = "UTC";
        public string? Slogan { get; set; }
        public string? ContactEmail { get; set; }
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public bool IsMaintenanceMode { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaDescription { get; set; }
        public string? SupportEmail { get; set; }
        public string? SupportPhone { get; set; }
        public string? LogoUrl { get; set; } // <- paste URL from UploadController
    }
}
