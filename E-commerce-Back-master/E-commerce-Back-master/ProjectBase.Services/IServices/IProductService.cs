 
using DataEntity.Models;
using DataEntity.ViewModels;
using ProjectBase.Services.Helpers.Parameters;

namespace ProjectBase.Services.IServices;

public interface IProductService
{
 
    Task<CategoryProductsViewModel> GetProductsAsync(ProductQueryModel queryModel);
    Task<ProductViewModel> CreateProduct(CreateProductViewModel createProductViewModel);
    Task<List<ProductSearchResultViewModel>> SearchProductsAsync(string searchText);
    Task<ProductViewModel?> GetProductById(int id);
    Task<(List<ProductViewModel> items, int totalCount)> GetFilteredProductsAsync(ProductFilterParameters parameters);
    Task<ProductViewModel?> UpdateProduct(int id, CreateProductViewModel updateModel);

   
    Task<ProductViewModel?> UpdateProductStatusAsync(int id, bool newStatus);

 
    Task<bool> SoftDeleteProductAsync(int id);

 
    Task<bool> DeleteProduct(int id);

 
    Task<ProductViewModel?> UpdateStockStatusAsync(int id, bool isOutOfStock); 
    Task<(List<ProductViewModel> items, int totalCount)> GetArchivedProductsAsync(ProductFilterParameters parameters);
    Task<bool> RestoreProductAsync(int id, bool restoreAsOutOfStock = false);

   
    Task<ProductViewModel?> SetAvailableAsync(int id);            // (true, false)
    Task<ProductViewModel?> SetOutOfStockVisibleAsync(int id);    // (true, true)
    Task<bool> ArchiveAsync(int id);                              // (false, false)
}
