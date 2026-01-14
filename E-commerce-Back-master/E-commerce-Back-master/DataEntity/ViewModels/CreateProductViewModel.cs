namespace DataEntity.ViewModels;

public class CreateProductViewModel
{
    public string Name { get; set; }
    public int BrandId { get; set; }
    public decimal OriginalPrice { get; set; }
    public int SalePercentage { get; set; }
    public int? CategoryId { get; set; }
    public string? CreatedBy { get; set; }

    public string? Image { get; set; }

    public bool Status { get; set; }  // Active by default
}