using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataEntity.Models;
using DataEntity.ViewModels.Content;
using Microsoft.EntityFrameworkCore;
using ProjectBase.Services.IServices;

namespace ProjectBase.Services.Services
{
    public class BannerService : IBannerService
    {
        private readonly ProjectBaseContext _db;
        private readonly IInputSanitizer _sanitizer;

        public BannerService(ProjectBaseContext db, IInputSanitizer sanitizer)
        {
            _db = db;
            _sanitizer = sanitizer;
        }

        public async Task<IEnumerable<BannerDto>> GetAllAsync()
        {
            // Returns all banners ordered by SortOrder then Id
            var list = await _db.Banners
                .AsNoTracking()
                .OrderBy(b => b.SortOrder)
                .ThenBy(b => b.Id)
                .ToListAsync();

            return list.Select(Map);
        }

        public async Task<BannerDto> CreateAsync(BannerCreateRequest req)
        {
            ValidateRequest(req, isUpdate: false);

            var b = new Banner
            {
                Title = _sanitizer.Clean(req.Title),
                Subtitle = _sanitizer.Clean(req.Subtitle),
                ImageUrl = NormalizeAndValidateImageUrl(req.ImageUrl),
                LinkUrl = NormalizeAndValidateLinkUrl(req.LinkUrl),
                SortOrder = Math.Max(0, req.SortOrder),
                IsActive = req.IsActive,
                StartAt = req.StartAt,
                EndAt = req.EndAt,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _db.Banners.AddAsync(b);
            await _db.SaveChangesAsync();
            return Map(b);
        }

        public async Task<BannerDto> UpdateAsync(int id, BannerUpdateRequest req)
        {
            ValidateRequest(req, isUpdate: true);

            var b = await _db.Banners.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Banner not found");

            b.Title = _sanitizer.Clean(req.Title);
            b.Subtitle = _sanitizer.Clean(req.Subtitle);

            if (!string.IsNullOrWhiteSpace(req.ImageUrl))
                b.ImageUrl = NormalizeAndValidateImageUrl(req.ImageUrl);

            b.LinkUrl = NormalizeAndValidateLinkUrl(req.LinkUrl);
            b.SortOrder = Math.Max(0, req.SortOrder);
            b.IsActive = req.IsActive;
            b.StartAt = req.StartAt;
            b.EndAt = req.EndAt;
            b.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Map(b);
        }

        public async Task DeleteAsync(int id)
        {
            var b = await _db.Banners.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException("Banner not found");
            _db.Banners.Remove(b); // Hard delete
            await _db.SaveChangesAsync();
        }

        private void ValidateRequest(BannerCreateRequest req, bool isUpdate)
        {
            // imageUrl is required on create; optional on update
            if (!isUpdate && string.IsNullOrWhiteSpace(req.ImageUrl))
                throw new ArgumentException("ImageUrl is required.", nameof(req.ImageUrl));

            if (req.SortOrder < 0)
                throw new ArgumentException("SortOrder must be >= 0.", nameof(req.SortOrder));

            if (req.StartAt.HasValue && req.EndAt.HasValue && req.StartAt >= req.EndAt)
                throw new ArgumentException("StartAt must be earlier than EndAt.", nameof(req.StartAt));
        }

        private string NormalizeAndValidateImageUrl(string? url)
        {
            var clean = _sanitizer.Clean(url);
            if (string.IsNullOrWhiteSpace(clean))
                throw new ArgumentException("ImageUrl is required.", nameof(url));

 
            if (!clean.StartsWith("/uploads/images/", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("ImageUrl must be under /uploads/images/.", nameof(url));

 

            return clean;
        }

        private string? NormalizeAndValidateLinkUrl(string? url)
        {
            var clean = _sanitizer.Clean(url);
            if (string.IsNullOrWhiteSpace(clean)) return null;

 
            var isHttp = clean.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                         clean.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
            var isLocal = clean.StartsWith("/", StringComparison.Ordinal);

            if (!isHttp && !isLocal)
                throw new ArgumentException("LinkUrl must be http(s) or local path starting with '/'.", nameof(url));

            return clean;
        }

        private static BannerDto Map(Banner b) => new()
        {
            Id = b.Id,
            Title = b.Title,
            Subtitle = b.Subtitle,
            ImageUrl = b.ImageUrl,
            LinkUrl = b.LinkUrl,
            SortOrder = b.SortOrder,
            IsActive = b.IsActive,
            StartAt = b.StartAt,
            EndAt = b.EndAt
        };
    }
}
