using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataEntity.ViewModels.Promotions;

namespace ProjectBase.Services.IServices
{
    public interface IPromotionService
    {
        Task<PagedResult<PromotionListItemDto>> GetAsync(PromotionFilterParams p);
        Task<PromotionDetailsDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(PromotionCreateDto dto, string createdBy);     // CHANGED
        Task<bool> UpdateAsync(int id, PromotionUpdateDto dto);              // CHANGED

        Task<bool> SoftDeleteAsync(int id);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);

        Task<int> AssignProductsAsync(int id, List<int> productIds);
        Task<int> ClearProductsAsync(int id);

        Task<int> AssignAllProductsAsync(int id, bool includeInactiveProducts, bool includeOutOfStock);
        Task<int> AssignByBrandsAsync(int id, List<int> brandIds);
        Task<int> AssignByCategoriesAsync(int id, List<int> categoryIds);

        Task<(int activated, int deactivated)> SyncStatusesNowAsync(DateTime nowUtc);
        bool IsActiveByTimeWindow(PromotionDetailsDto p, DateTime nowUtc);
    }
}
