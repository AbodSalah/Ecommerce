using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DataEntity.ViewModels.Promotions
{
  
    public enum PromotionScope
    {
        None = 0,
        AllProducts = 1,
        ByBrand = 2,
        ByCategory = 3
    }

    public class PromotionTargetingDto
    {
        public PromotionScope Scope { get; set; } = PromotionScope.None;
        public List<int>? BrandIds { get; set; }
        public List<int>? CategoryIds { get; set; }
        public bool IncludeInactiveProducts { get; set; } = false;
        public bool IncludeOutOfStock { get; set; } = true;
    }

    public class AssignProductsDto
    {
        public List<int> ProductIds { get; set; } = new();
    }
    public class AssignBrandsDto
    {
        public List<int> BrandIds { get; set; } = new();
    }
    public class AssignCategoriesDto
    {
        public List<int> CategoryIds { get; set; } = new();
    }
    public class AssignAllDto
    {
        public bool IncludeInactiveProducts { get; set; } = false;
        public bool IncludeOutOfStock { get; set; } = true;
    }

 
    public class PromotionCreateDto
    {
        [Required] public string Title { get; set; } = null!;
        public string? Subtitle { get; set; }
        public string? Description { get; set; }
        [Required] public string CtaLink { get; set; } = null!;
        [Required] public string ImageUrl { get; set; } = null!;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

      
        [Range(0, 100)]
        public decimal? DiscountPercentage { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? DiscountAmount { get; set; }
    }

 
    public class PromotionUpdateDto
    {
        [Required] public string Title { get; set; } = null!;
        public string? Subtitle { get; set; }
        public string? Description { get; set; }
        [Required] public string CtaLink { get; set; } = null!;
        [Required] public string ImageUrl { get; set; } = null!;

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        //public int? Status { get; set; } // 1=Active, 2=Deleted, 3=Deactive

        [Range(0, 100)]
        public decimal? DiscountPercentage { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? DiscountAmount { get; set; }

 
        public List<int>? ProductIds { get; set; }

       
        public PromotionTargetingDto? Targeting { get; set; }
    }

    public class PromotionListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
        public int LinkedProducts { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class PromotionDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Subtitle { get; set; }
        public string? Description { get; set; }
        public string CtaLink { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public int Status { get; set; } // 1,2,3
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal? DiscountAmount { get; set; }
        public List<int> ProductIds { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class PromotionFilterParams
    {
        public string? Keyword { get; set; }
        public int? Status { get; set; }
        public bool? ActiveNow { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
    }

    public class PagedResult<T>
    {
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public List<T> Items { get; set; } = new();
    }
}
