using DataEntity.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBase.Services.IServices
{
    public interface IGeneralSettingsService
    {
        Task<GeneralSettingsResponse> GetAsync();
        Task<GeneralSettingsResponse> UpdateAsync(UpdateGeneralSettingsRequest req);
    }
}
