using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataEntity.Models;
using DataEntity.ViewModels.Promotions;
using Microsoft.EntityFrameworkCore;
using ProjectBase.Services.IServices;

namespace ProjectBase.Services.Services
{
    public class PromotionService : IPromotionService
    {
        private readonly ProjectBaseContext _context;

        private const int STATUS_ACTIVE = 1;
        private const int STATUS_DELETED = 2;
        private const int STATUS_DEACTIVE = 3;

        public PromotionService(ProjectBaseContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<PromotionListItemDto>> GetAsync(PromotionFilterParams p)
        {
            p = p ?? new PromotionFilterParams();

            var now = DateTime.UtcNow;

            var query = _context.Promotions.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(p.Keyword))
            {
                var k = p.Keyword.Trim();
                query = query.Where(x =>
                    x.Title.Contains(k) ||
                    (x.Description != null && x.Description.Contains(k)) ||
                    (x.Subtitle != null && x.Subtitle.Contains(k)));
            }

            if (p.Status.HasValue)
            {
                query = query.Where(x => x.Status == p.Status.Value);
            }

            if (p.ActiveNow.HasValue && p.ActiveNow.Value)
            {
                query = query.Where(x =>
                    x.Status == STATUS_ACTIVE &&
                    (x.StartDate == null || x.StartDate <= now) &&
                    (x.EndDate == null || x.EndDate >= now));
            }

            if (p.From.HasValue)
            {
                var from = p.From.Value;
                query = query.Where(x => x.EndDate == null || x.EndDate >= from);
            }
            if (p.To.HasValue)
            {
                var to = p.To.Value;
                query = query.Where(x => x.StartDate == null || x.StartDate <= to);
            }

            query = query.OrderByDescending(x => x.UpdatedAt).ThenByDescending(x => x.Id);

            var totalCount = await query.CountAsync();

            var page = Math.Max(1, p.Page);
            var size = Math.Max(1, p.Size);
            var items = await query
                .Skip((page - 1) * size)
                .Take(size)
                .Select(x => new PromotionListItemDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Status = x.Status,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    DiscountPercentage = x.DiscountPercentage,
                    DiscountAmount = x.DiscountAmount,
                    UpdatedAt = x.UpdatedAt
                })
                .ToListAsync();

            var pageIds = items.Select(i => i.Id).ToList();
            var counts = await _context.Products
                .Where(pdt => pdt.PromotionId != null && pageIds.Contains(pdt.PromotionId.Value))
                .GroupBy(pdt => pdt.PromotionId!.Value)
                .Select(g => new { PromotionId = g.Key, Cnt = g.Count() })
                .ToListAsync();

            var cntMap = counts.ToDictionary(x => x.PromotionId, x => x.Cnt);
            foreach (var it in items)
                it.LinkedProducts = cntMap.TryGetValue(it.Id, out var c) ? c : 0;

            return new PagedResult<PromotionListItemDto>
            {
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)size),
                CurrentPage = page,
                Items = items
            };
        }

        public async Task<PromotionDetailsDto?> GetByIdAsync(int id)
        {
            var e = await _context.Promotions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return null;

            var productIds = await _context.Products
                .AsNoTracking()
                .Where(p => p.PromotionId == id)
                .Select(p => p.Id)
                .ToListAsync();

            return new PromotionDetailsDto
            {
                Id = e.Id,
                Title = e.Title,
                Subtitle = e.Subtitle,
                Description = e.Description,
                CtaLink = e.CtaLink,
                ImageUrl = e.ImageUrl,
                Status = e.Status,
                StartDate = e.StartDate,
                EndDate = e.EndDate,
                DiscountPercentage = e.DiscountPercentage,
                DiscountAmount = e.DiscountAmount,
                ProductIds = productIds,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt,
                CreatedBy = e.CreatedBy
            };
        }

        public async Task<int> CreateAsync(PromotionCreateDto dto, string createdBy)
        {
            ValidateDiscounts(dto.DiscountAmount, dto.DiscountPercentage);
            ValidateDates(dto.StartDate, dto.EndDate);

            var e = new Promotion
            {
                Title = dto.Title,
                Subtitle = dto.Subtitle,
                Description = dto.Description,
                CtaLink = dto.CtaLink,
                ImageUrl = dto.ImageUrl,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                DiscountPercentage = dto.DiscountPercentage,
                DiscountAmount = dto.DiscountAmount,
                Status = STATUS_DEACTIVE,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CreatedBy = createdBy
            };

            await _context.Promotions.AddAsync(e);
            await _context.SaveChangesAsync();

            await AutoFlipStatusByTimeWindowAsync(e);
            return e.Id;
        }

        public async Task<bool> UpdateAsync(int id, PromotionUpdateDto dto)
        {
            var e = await _context.Promotions.FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return false;

            ValidateDiscounts(dto.DiscountAmount, dto.DiscountPercentage);
            ValidateDates(dto.StartDate, dto.EndDate);

            e.Title = dto.Title;
            e.Subtitle = dto.Subtitle;
            e.Description = dto.Description;
            e.CtaLink = dto.CtaLink;
            e.ImageUrl = dto.ImageUrl;
            e.StartDate = dto.StartDate;
            e.EndDate = dto.EndDate;
            e.DiscountPercentage = dto.DiscountPercentage;
            e.DiscountAmount = dto.DiscountAmount;
            e.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            if (dto.ProductIds != null)
                await AssignProductsAsync(e.Id, dto.ProductIds);

            if (dto.Targeting != null)
                await ApplyTargetingAsync(e.Id, dto.Targeting);

            await AutoFlipStatusByTimeWindowAsync(e);

            return true;
        }
        public async Task<bool> SoftDeleteAsync(int id)
        {
            var e = await _context.Promotions.FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return false;

            e.Status = STATUS_DELETED;
            e.UpdatedAt = DateTime.UtcNow;

            var current = await _context.Products.Where(p => p.PromotionId == id).ToListAsync();
            foreach (var p in current) p.PromotionId = null;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var e = await _context.Promotions.FirstOrDefaultAsync(x => x.Id == id);
            if (e == null || e.Status == STATUS_DELETED) return false;

            e.Status = STATUS_ACTIVE;
            e.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var e = await _context.Promotions.FirstOrDefaultAsync(x => x.Id == id);
            if (e == null || e.Status == STATUS_DELETED) return false;

            e.Status = STATUS_DEACTIVE;
            e.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> AssignProductsAsync(int id, List<int> productIds)
        {
            var promo = await _context.Promotions.FirstOrDefaultAsync(x => x.Id == id);
            if (promo == null) throw new KeyNotFoundException("Promotion not found.");

            var current = await _context.Products.Where(p => p.PromotionId == id).ToListAsync();
            foreach (var p in current) p.PromotionId = null;

            if (productIds != null && productIds.Count > 0)
            {
                var toAssign = await _context.Products.Where(p => productIds.Contains(p.Id)).ToListAsync();
                foreach (var p in toAssign) p.PromotionId = id;
            }

            await _context.SaveChangesAsync();
            return productIds?.Count ?? 0;
        }

        public async Task<int> ClearProductsAsync(int id)
        {
            var current = await _context.Products.Where(p => p.PromotionId == id).ToListAsync();
            foreach (var p in current) p.PromotionId = null;
            await _context.SaveChangesAsync();
            return current.Count;
        }

        public async Task<int> AssignAllProductsAsync(int id, bool includeInactiveProducts, bool includeOutOfStock)
        {
            var q = _context.Products.AsQueryable();
            if (!includeInactiveProducts) q = q.Where(p => p.Status);
            if (!includeOutOfStock) q = q.Where(p => !p.IsOutOfStock);

            var ids = await q.Select(p => p.Id).ToListAsync();
            return await AssignProductsAsync(id, ids);
        }

        public async Task<int> AssignByBrandsAsync(int id, List<int> brandIds)
        {
            if (brandIds == null || brandIds.Count == 0)
                return await AssignProductsAsync(id, new List<int>());

            var ids = await _context.Products
                .Where(p => brandIds.Contains(p.BrandId))
                .Select(p => p.Id)
                .ToListAsync();

            return await AssignProductsAsync(id, ids);
        }

        public async Task<int> AssignByCategoriesAsync(int id, List<int> categoryIds)
        {
            if (categoryIds == null || categoryIds.Count == 0)
                return await AssignProductsAsync(id, new List<int>());

            var ids = await _context.Products
                .Where(p => p.CategoryId != null && categoryIds.Contains(p.CategoryId!.Value))
                .Select(p => p.Id)
                .ToListAsync();

            return await AssignProductsAsync(id, ids);
        }

        private async Task ApplyTargetingAsync(int promotionId, PromotionTargetingDto targeting)
        {
            switch (targeting.Scope)
            {
                case PromotionScope.AllProducts:
                    await AssignAllProductsAsync(
                        promotionId,
                        includeInactiveProducts: targeting.IncludeInactiveProducts,
                        includeOutOfStock: targeting.IncludeOutOfStock);
                    break;

                case PromotionScope.ByBrand:
                    await AssignByBrandsAsync(promotionId, targeting.BrandIds ?? new());
                    break;

                case PromotionScope.ByCategory:
                    await AssignByCategoriesAsync(promotionId, targeting.CategoryIds ?? new());
                    break;

                case PromotionScope.None:
                default:
                    break;
            }
        }

        public async Task<(int activated, int deactivated)> SyncStatusesNowAsync(DateTime nowUtc)
        {
            var toActivate = await _context.Promotions
                .Where(x => x.Status != STATUS_ACTIVE && x.Status != STATUS_DELETED &&
                            (x.StartDate == null || x.StartDate <= nowUtc) &&
                            (x.EndDate == null || x.EndDate >= nowUtc))
                .ToListAsync();

            foreach (var p in toActivate)
            {
                p.Status = STATUS_ACTIVE;
                p.UpdatedAt = nowUtc;
            }

            var toDeactivate = await _context.Promotions
                .Where(x => x.Status == STATUS_ACTIVE && x.EndDate != null && x.EndDate < nowUtc)
                .ToListAsync();

            foreach (var p in toDeactivate)
            {
                p.Status = STATUS_DEACTIVE;
                p.UpdatedAt = nowUtc;
            }

            var a = toActivate.Count;
            var d = toDeactivate.Count;

            if (a > 0 || d > 0)
                await _context.SaveChangesAsync();

            return (a, d);
        }

        public bool IsActiveByTimeWindow(PromotionDetailsDto p, DateTime nowUtc)
        {
            return p.Status == STATUS_ACTIVE &&
                   (p.StartDate == null || p.StartDate <= nowUtc) &&
                   (p.EndDate == null || p.EndDate >= nowUtc);
        }

        private static void ValidateDiscounts(decimal? amount, decimal? percent)
        {
            if (amount.HasValue && amount.Value < 0)
                throw new ArgumentException("DiscountAmount cannot be negative.");
            if (percent.HasValue && (percent.Value < 0 || percent.Value > 100))
                throw new ArgumentException("DiscountPercentage must be between 0 and 100.");
        }

        private static void ValidateDates(DateTime? start, DateTime? end)
        {
            if (end.HasValue && start.HasValue && end < start)
                throw new ArgumentException("EndDate cannot be earlier than StartDate.");
        }

        private async Task AutoFlipStatusByTimeWindowAsync(Promotion e)
        {
            var now = DateTime.UtcNow;

            var inWindow = (e.StartDate == null || e.StartDate <= now) &&
                           (e.EndDate == null || e.EndDate >= now);

            if (e.Status != STATUS_DELETED)
            {
                if (inWindow && e.Status != STATUS_ACTIVE)
                    e.Status = STATUS_ACTIVE;

                if (!inWindow && e.EndDate != null && e.EndDate < now && e.Status != STATUS_DEACTIVE)
                    e.Status = STATUS_DEACTIVE;
            }

            e.UpdatedAt = now;
            await _context.SaveChangesAsync();
        }
    }
}
