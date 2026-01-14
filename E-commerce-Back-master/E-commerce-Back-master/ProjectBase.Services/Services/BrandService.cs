using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.EntityFrameworkCore;
using ProjectBase.Services.IServices;

namespace ProjectBase.Services.Services
{
    public class BrandService : IBrandService
    {
        private readonly ProjectBaseContext _context;

        public BrandService(ProjectBaseContext context)
        {
            _context = context;
        }

        public async Task <List<BrandViewModel>> GetAllBrands(BrandQueryModel queryModel)
        {
            var status = queryModel.Active ? (int)ProjectBase.Core.GeneralEnums.StatusEnum.Active : 0;
            var limit = queryModel.Limit > 0 ? queryModel.Limit : 10;
            var brands = await _context.Brands
                .Where(e => e.Status == status)
                .Take(limit)
                .ToListAsync();
            return brands.Select(e => new BrandViewModel(e)).ToList();
        }

        public async Task<BrandViewModel> CreateBrandAsync(CreateBrandRequestViewModel request, string createdBy)
        {
            var exists = await _context.Brands
                .AnyAsync(b => b.Name.ToLower() == request.Name.ToLower());
            if (exists)
                throw new InvalidOperationException("Brand name already exists.");

            var entity = new Brand
            {
                Name = request.Name,
                Logo = request.Logo,
                Status = (int)request.Status,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };
            _context.Brands.Add(entity);
            await _context.SaveChangesAsync();
            return new BrandViewModel(entity);
        }
    }
}
