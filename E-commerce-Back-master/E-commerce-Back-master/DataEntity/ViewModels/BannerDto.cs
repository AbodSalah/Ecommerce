using System;

namespace DataEntity.ViewModels.Content
{
    public class BannerDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string ImageUrl { get; set; } = "";
        public string? LinkUrl { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime? StartAt { get; set; }
        public DateTime? EndAt { get; set; }
    }

    public class BannerCreateRequest
    {
        public string? Title { get; set; }
        public string? Subtitle { get; set; }
        public string ImageUrl { get; set; } = ""; // comes from UploadController
        public string? LinkUrl { get; set; }
        public int SortOrder { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public DateTime? StartAt { get; set; }
        public DateTime? EndAt { get; set; }
    }

    public class BannerUpdateRequest : BannerCreateRequest { }
}
