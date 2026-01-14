using DataEntity.ViewModels.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBase.Services.IServices
{
    public interface IBannerService
    {
        Task<IEnumerable<BannerDto>> GetAllAsync();
        Task<BannerDto> CreateAsync(BannerCreateRequest req);
        Task<BannerDto> UpdateAsync(int id, BannerUpdateRequest req);
        Task DeleteAsync(int id);
    }
}