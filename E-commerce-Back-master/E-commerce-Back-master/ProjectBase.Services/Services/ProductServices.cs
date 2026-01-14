using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectBase.Services.Helpers;
using ProjectBase.Services.Helpers.Parameters;
using ProjectBase.Services.IServices;

namespace ProjectBase.Services.Services;

public class ProductServices : IProductService
{
    private readonly ProjectBaseContext _context;
    private readonly ILogger<ProductServices> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IPromotionPricingService _promotionPricing;

    public ProductServices(
        ProjectBaseContext context,
        ILogger<ProductServices> logger,
        IHttpContextAccessor httpContextAccessor,
        IPromotionPricingService promotionPricing
    )
    {
        _context = context;
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _promotionPricing = promotionPricing;
    }

    public async Task<CategoryProductsViewModel> GetProductsAsync(ProductQueryModel queryModel)
    {
        _logger.LogInformation("Fetching products with query: {@Query}", queryModel);

        queryModel.PageNumber = Math.Max(1, queryModel.PageNumber);
        queryModel.PageSize = Math.Max(1, queryModel.PageSize);

        var productsQuery = _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Promotion)  
            .Where(p => p.Status)
            .AsQueryable();

        var totalCount = await productsQuery.CountAsync();
        var meta = new MetaViewModel(totalCount, queryModel.PageNumber, queryModel.PageSize);

        var sorted = CollectionUtils.ApplySorting(productsQuery.AsEnumerable(), queryModel.SortBy);
        var paged = CollectionUtils.ApplyPagination(sorted, queryModel.PageNumber, queryModel.PageSize);

        var viewModel = BuildProduct(paged);
        return new CategoryProductsViewModel(viewModel, meta);
    }

    public async Task<ProductViewModel> CreateProduct(CreateProductViewModel createProductViewModel)
    {
        try
        {
            _logger.LogInformation("Attempting to create product: {@Model}", createProductViewModel);

            if (!await _context.Brands.AnyAsync(b => b.Id == createProductViewModel.BrandId))
                throw new ApplicationException("Brand does not exist");

            if (!await _context.Categories.AnyAsync(c => c.Id == createProductViewModel.CategoryId))
                throw new ApplicationException("Category does not exist");

            var product = new Product
            {
                Name = createProductViewModel.Name,
                BrandId = createProductViewModel.BrandId,
                OriginalPrice = createProductViewModel.OriginalPrice,
                SalePercentage = createProductViewModel.SalePercentage,
                Status = createProductViewModel.Status,
                IsOutOfStock = false,
                CreatedBy = createProductViewModel.CreatedBy ?? "system",
                Image = createProductViewModel.Image,
                CreatedAt = DateTime.Now,
                CategoryId = createProductViewModel.CategoryId
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product created with ID {Id}", product.Id);

            var result = BuildProduct(new List<Product> { product }).SingleOrDefault();
            return result!;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating product");
            throw;
        }
    }

    public async Task<List<ProductSearchResultViewModel>> SearchProductsAsync(string searchText)
    {
        _logger.LogInformation("Searching products with keyword: {Keyword}", searchText);

        if (string.IsNullOrWhiteSpace(searchText))
            return new List<ProductSearchResultViewModel>();

        searchText = searchText.ToLower();

        var products = await _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Promotion)  
            .Where(p => p.Status &&
                        (p.Name.ToLower().Contains(searchText) ||
                        (p.Category != null && p.Category.Name.ToLower().Contains(searchText))))
            .ToListAsync();

        _logger.LogInformation("Search returned {Count} products", products.Count);

        var now = DateTime.UtcNow;

        return products.Select(p =>
        {
            var discounted = _promotionPricing.GetDiscountedUnitPrice(p, now);
            var isOnSale = discounted < p.OriginalPrice;

            return new ProductSearchResultViewModel
            {
                Id = p.Id,
                Name = p.Name,
                ImageUrl = p.Image,
                OriginalPrice = p.OriginalPrice,   // قبل الخصم
                SalePercentage = p.SalePercentage,  
                IsOnSale = isOnSale,
                CurrentPrice = discounted,         // بعد خصم الحملة
                Brand = new BrandViewModel(p.Brand),
                Categories = p.Category != null
                    ? new List<CategoryViewModel> { new(p.Category.Id, p.Category.Name) }
                    : new List<CategoryViewModel>()
            };
        }).ToList();
    }

    public async Task<ProductViewModel?> GetProductById(int id)
    {
        _logger.LogInformation("Fetching product with ID {Id}", id);

        var product = await _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Promotion)
            .FirstOrDefaultAsync(p => p.Id == id && p.Status);

        if (product == null)
        {
            _logger.LogWarning("Product with ID {Id} not found", id);
            return null;
        }

        return new ProductViewModel(
            product,
            new BrandViewModel(product.Brand),
            product.Category != null
                ? new List<CategoryViewModel> { new(product.Category.Id, product.Category.Name) }
                : new List<CategoryViewModel>()
        );
    }

    public async Task<(List<ProductViewModel> items, int totalCount)> GetFilteredProductsAsync(ProductFilterParameters parameters)
    {
        _logger.LogInformation("Filtering products with parameters: {@Params}", parameters);

        var query = _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Include(p => p.Promotion)
            .Where(p => p.Status || (!p.Status && p.IsOutOfStock))
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(parameters.SearchValue))
            query = query.Where(p => p.Name.Contains(parameters.SearchValue));

        if (parameters.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == parameters.CategoryId.Value);

        if (parameters.Status.HasValue)
            query = query.Where(p => p.Status == Convert.ToBoolean(parameters.Status.Value));

        query = query.OrderByDescending(p => p.CreatedAt);

        var totalCount = await query.CountAsync();
        var products = await query
            .Skip((parameters.Page - 1) * parameters.Size)
            .Take(parameters.Size)
            .ToListAsync();

        _logger.LogInformation("Filter returned {Count} products", products.Count);

        var result = products.Select(ToVm).ToList();

        return (result, totalCount);
    }

    public async Task<ProductViewModel?> UpdateProduct(int id, CreateProductViewModel updateModel)
    {
        try
        {
            _logger.LogInformation("Attempting to update product with ID {Id}", id);

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {Id} not found for update", id);
                return null;
            }

            if (!await _context.Brands.AnyAsync(b => b.Id == updateModel.BrandId))
                throw new ApplicationException("Brand does not exist");

            if (!await _context.Categories.AnyAsync(c => c.Id == updateModel.CategoryId))
                throw new ApplicationException("Category does not exist");

            product.Name = updateModel.Name;
            product.BrandId = updateModel.BrandId;
            product.OriginalPrice = updateModel.OriginalPrice;
            product.SalePercentage = updateModel.SalePercentage;
            product.Status = updateModel.Status;
            product.CategoryId = updateModel.CategoryId;
            product.Image = updateModel.Image;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Product with ID {Id} updated successfully", id);
            return BuildProduct(new List<Product> { product }).SingleOrDefault();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating product with ID {Id}", id);
            throw;
        }
    }

    public async Task<ProductViewModel?> UpdateProductStatusAsync(int id, bool newStatus)
    {
        var product = await _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return null;

        product.Status = newStatus;
        await _context.SaveChangesAsync();

        await WriteAudit(
            action: "Update Product Status",
            description: $"Product ID {id} status updated to {(newStatus ? "Active" : "Inactive")}",
            requestDetails: $"{{\"productId\":{id},\"newStatus\":{newStatus.ToString().ToLower()}}}"
        );

        return ToVm(product);
    }

    public async Task<bool> SoftDeleteProductAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return false;

        product.Status = false;
        product.IsOutOfStock = true;

        await _context.SaveChangesAsync();

        await WriteAudit(
            action: "Soft Hide Product",
            description: $"Product ID {id} soft-hidden (hidden from users, visible to admin).",
            requestDetails: $"{{\"productId\":{id},\"Status\":false,\"IsOutOfStock\":true}}"
        );

        return true;
    }

    public async Task<bool> DeleteProduct(int id)
    {
        try
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                _logger.LogWarning("Product with ID {Id} not found for archive", id);
                return false;
            }

            product.Status = false;
            product.IsOutOfStock = false;

            await _context.SaveChangesAsync();

            await WriteAudit(
                action: "Archive Product",
                description: $"Product ID {id} archived (hidden from admin and users).",
                requestDetails: $"{{\"productId\":{id},\"Status\":false,\"IsOutOfStock\":false}}"
            );

            _logger.LogInformation("Product with ID {Id} archived successfully", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while archiving product with ID {Id}", id);
            throw;
        }
    }

    public async Task<ProductViewModel?> UpdateStockStatusAsync(int id, bool isOutOfStock)
    {
        var product = await _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return null;

        var oldValue = product.IsOutOfStock;

        product.IsOutOfStock = isOutOfStock;
        await _context.SaveChangesAsync();

        await WriteAudit(
            action: "Update Product Stock Status",
            description: $"Product ID {id} IsOutOfStock changed from {oldValue.ToString().ToLower()} to {isOutOfStock.ToString().ToLower()}",
            requestDetails: $"{{\"productId\":{id},\"is_out_of_stock\":{isOutOfStock.ToString().ToLower()}}}"
        );

        return ToVm(product);
    }

    public async Task<(List<ProductViewModel> items, int totalCount)> GetArchivedProductsAsync(ProductFilterParameters parameters)
    {
        var query = _context.Products
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .Where(p => !p.Status && !p.IsOutOfStock)
            .OrderByDescending(p => p.CreatedAt)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(parameters.SearchValue))
            query = query.Where(p => p.Name.Contains(parameters.SearchValue));

        if (parameters.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == parameters.CategoryId.Value);

        var totalCount = await query.CountAsync();
        var list = await query
            .Skip((parameters.Page - 1) * parameters.Size)
            .Take(parameters.Size)
            .ToListAsync();

        return (list.Select(ToVm).ToList(), totalCount);
    }

    public async Task<bool> RestoreProductAsync(int id, bool restoreAsOutOfStock = false)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return false;

        product.Status = true;
        product.IsOutOfStock = restoreAsOutOfStock;

        await _context.SaveChangesAsync();

        await WriteAudit(
            action: "Restore Product",
            description: $"Product ID {id} restored. IsOutOfStock={restoreAsOutOfStock.ToString().ToLower()}",
            requestDetails: $"{{\"productId\":{id},\"Status\":true,\"IsOutOfStock\":{restoreAsOutOfStock.ToString().ToLower()}}}"
        );

        return true;
    }

    // اختصار للحالة (Status=true, IsOutOfStock=false)
    public async Task<ProductViewModel?> SetAvailableAsync(int id)
    {
        var p = await _context.Products
            .Include(x => x.Brand)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null) return null;

        p.Status = true;
        p.IsOutOfStock = false;
        await _context.SaveChangesAsync();

        await WriteAudit(
            "Set Product Available",
            $"Product ID {id} set to (Status=true, IsOutOfStock=false)",
            $"{{\"productId\":{id},\"Status\":true,\"IsOutOfStock\":false}}"
        );

        return ToVm(p);
    }

    //  (Status=true, IsOutOfStock=true)
    public async Task<ProductViewModel?> SetOutOfStockVisibleAsync(int id)
    {
        var p = await _context.Products
            .Include(x => x.Brand)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null) return null;

        p.Status = true;
        p.IsOutOfStock = true;
        await _context.SaveChangesAsync();

        await WriteAudit(
            "Set Product OutOfStock Visible",
            $"Product ID {id} set to (Status=true, IsOutOfStock=true)",
            $"{{\"productId\":{id},\"Status\":true,\"IsOutOfStock\":true}}"
        );

        return ToVm(p);
    }

 
    public async Task<bool> ArchiveAsync(int id)
    {
        return await DeleteProduct(id);  // (Status=false, IsOutOfStock=false)
    }


    // Helpers

    private ProductViewModel ToVm(Product p)
    {
        var brandVm = p.Brand != null ? new BrandViewModel(p.Brand) : null;
        var categories = p.Category != null
            ? new List<CategoryViewModel> { new(p.Category.Id, p.Category.Name) }
            : new List<CategoryViewModel>();

        var vm = new ProductViewModel(p, brandVm!, categories);
        return vm;
    }

    private IEnumerable<ProductViewModel> BuildProduct(IEnumerable<Product> products)
        => products.Select(ToVm);

    private async Task WriteAudit(string action, string description, string requestDetails)
    {
        var log = new AuditLog
        {
            Action = action,
            Controller = "ProductsController",
            IpAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "N/A",
            Description = description,
            CreatedBy = _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "System",
            CreatedOn = DateTime.UtcNow,
            Status = 1,
            RequestDetails = requestDetails
        };
        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}
