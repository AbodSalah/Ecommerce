using System;
using System.Collections.Generic;

namespace DataEntity.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int BrandId { get; set; }

    public decimal OriginalPrice { get; set; }

    public int SalePercentage { get; set; }

    public bool Status { get; set; }
    public bool IsOutOfStock { get; set; }  


    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public string? Image { get; set; }

    public int? CategoryId { get; set; }

     public int? PromotionId { get; set; }

    public virtual Brand Brand { get; set; } = null!;

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual Category? Category { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Promotion? Promotion { get; set; }

    public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
}
