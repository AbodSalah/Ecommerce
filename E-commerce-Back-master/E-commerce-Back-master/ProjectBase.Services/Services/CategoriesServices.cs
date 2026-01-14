using System.Linq.Dynamic.Core;
using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProjectBase.Core;
using ProjectBase.Services.IServices;
using ProjectBase.Services.Helpers;
using CollectionUtils = ProjectBase.Services.Helpers.CollectionUtils;

namespace ProjectBase.Services.Services;

public class CategoriesServices : ICategoriesService
{
    private readonly ProjectBaseContext _context;
    private readonly ILogger<CategoriesServices> _logger;

    public CategoriesServices(ProjectBaseContext context, ILogger<CategoriesServices> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<CategoryProductsViewModel> GetCategoryProductsById(int id, CategoryQueryModel queryModel)
    {
        var category = await GetCategoryViewModelById(id);
        if (category == null) return null;

        var allCategoryIds = await GetAllSubcategoryIds(id);
        var productsQuery = await BuildProductsQuery(allCategoryIds);

        var filtered = CollectionUtils.ApplySorting(productsQuery, queryModel.SortBy);
        filtered = CollectionUtils.ApplyPagination(filtered, queryModel.Page, queryModel.PageSize);

        var products = filtered.Select(p => new ProductViewModel(
            p,
            p.Brand != null ? new BrandViewModel(p.Brand) : null,
            p.Category != null ? new List<CategoryViewModel> { new(p.Category.Id, p.Category.Name) } : new List<CategoryViewModel>()
        ));

        var total = productsQuery.Count();
        var meta = new MetaViewModel(total, queryModel.Page, queryModel.PageSize);

        return new CategoryProductsViewModel(products, meta, category);
    }

    private async Task<CategoryViewModel?> GetCategoryViewModelById(int id)
    {
        var productCount = await _context.Products.CountAsync(p => p.CategoryId == id);
        var category = await _context.Categories.FindAsync(id);
        return category != null ? new CategoryViewModel(category, productCount) : null;
    }

    private async Task<IEnumerable<Product>> BuildProductsQuery(IEnumerable<int> categoryIds)
    {
        var data = await _context.Products
            .Where(p => p.CategoryId.HasValue && categoryIds.Contains(p.CategoryId.Value))
            .Include(p => p.Brand)
            .Include(p => p.Category)
            .ToListAsync();

        return data;
    }

    private async Task<int> CountDistinctProductsInCategories(IEnumerable<int> categoryIds)
    {
        return await _context.Products
            .Where(p => p.CategoryId.HasValue && categoryIds.Contains(p.CategoryId.Value))
            .Select(p => p.Id)
            .Distinct()
            .CountAsync();
    }

    private async Task<HashSet<int>> GetAllSubcategoryIds(int categoryId)
    {
        var result = new HashSet<int> { categoryId };
        var allCategories = await _context.Categories.ToListAsync();
        var queue = new Queue<int>();
        queue.Enqueue(categoryId);

        while (queue.Count > 0)
        {
            var currentId = queue.Dequeue();
            var children = allCategories.Where(c => c.ParentId == currentId);
            foreach (var child in children)
            {
                if (result.Add(child.Id))
                    queue.Enqueue(child.Id);
            }
        }

        return result;
    }

    public async Task<List<CategoryViewModel>> GetAllCategories()
    {
        var allCategories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
        var productCounts = await _context.Products
            .GroupBy(p => p.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(g => g.CategoryId ?? 0, g => g.Count);

        var categoryVMs = allCategories.Select(c => new CategoryViewModel(
            c, productCounts.TryGetValue(c.Id, out var count) ? count : 0)).ToList();

        var categoryDict = categoryVMs.ToDictionary(c => c.Id);
        List<CategoryViewModel> rootCategories = new();

        foreach (var category in allCategories)
        {
            if (category.ParentId == null)
            {
                rootCategories.Add(categoryDict[category.Id]);
            }
            else if (categoryDict.TryGetValue(category.ParentId.Value, out var parent))
            {
                parent.SubCategories.Add(categoryDict[category.Id]);
                parent.ProductNumber += categoryDict[category.Id].ProductNumber;
            }
        }

        return rootCategories;
    }

    public async Task<CategoryViewModel> AddNewCategory(CreateCategoryViewModel model)
    {
        if (model.ParentId.HasValue && !await _context.Categories.AnyAsync(e => e.Id == model.ParentId))
            throw new ArgumentException($"Parent with id = {model.ParentId} not found!");

        var name = (model.Name ?? string.Empty).Trim();

     
        var exists = await _context.Categories
            .AnyAsync(c => EF.Functions.Collate(c.Name, "utf8mb4_0900_ai_ci") == name);

        if (exists)
            throw new ArgumentException("Category name already exists");

        var category = new Category
        {
            Name = name,
            Image = model.Image,
            ParentId = model.ParentId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            Status = true
        };

        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("New category created: {Name}", category.Name);
        return new CategoryViewModel(category, 0);
    }

    public async Task<CategoryViewModel> UpdateCategory(int id, UpdateCategoryViewModel model)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
            throw new ArgumentException($"Category with id = {id} not found!");

        if (model.ParentId.HasValue)
        {
            if (model.ParentId == id)
                throw new ArgumentException("Category cannot be its own parent!");
            // Prevent loops (loop in hierarchy)
            var allDescendants = await GetAllSubcategoryIds(id);
            if (allDescendants.Contains(model.ParentId.Value))
                throw new ArgumentException("Category cannot be assigned to one of its subcategories!");
        }

        category.Name = model.Name;
        category.Image = model.Image;
        category.Status = model.Status;
        category.ParentId = model.ParentId;
        category.UpdatedAt = DateTime.Now;

        _context.Categories.Update(category);
        await _context.SaveChangesAsync();

        var productCount = await _context.Products.CountAsync(p => p.CategoryId == category.Id);
        return new CategoryViewModel(category, productCount);
    }

    public async Task<bool> DeleteCategory(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
            throw new ArgumentException($"Category with id = {id} not found!");

        if (await _context.Products.AnyAsync(p => p.CategoryId == id))
            throw new InvalidOperationException("Cannot delete category linked to products.");

        if (await _context.Categories.AnyAsync(c => c.ParentId == id))
            throw new InvalidOperationException("Cannot delete category with subcategories.");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return true;
    }
}
