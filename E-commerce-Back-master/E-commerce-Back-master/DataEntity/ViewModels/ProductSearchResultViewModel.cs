using DataEntity.ViewModels;

public class ProductSearchResultViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public int SalePercentage { get; set; }
    public decimal OriginalPrice { get; set; }
    public decimal CurrentPrice { get; set; }
    public bool IsOnSale { get; set; }
    public BrandViewModel Brand { get; set; }
    public List<CategoryViewModel> Categories { get; set; } = [];
}