using System;
using System.Threading.Tasks;
using DataEntity.Models;
using DataEntity.ViewModels;
 
using Microsoft.EntityFrameworkCore;
using ProjectBase.Services.IServices;
 

namespace ProjectBase.Services.Services
{
    public class GeneralSettingsService : IGeneralSettingsService
    {
        private readonly ProjectBaseContext _db;
        private readonly IInputSanitizer _sanitizer;

        public GeneralSettingsService(ProjectBaseContext db, IInputSanitizer sanitizer)
        {
            _db = db;
            _sanitizer = sanitizer;
        }

        public async Task<GeneralSettingsResponse> GetAsync()
        {
            var s = await _db.Set<GeneralSettings>().AsNoTracking().FirstAsync(x => x.Id == 1);
            return Map(s);
        }

        public async Task<GeneralSettingsResponse> UpdateAsync(UpdateGeneralSettingsRequest req)
        {
             
            if (string.IsNullOrWhiteSpace(req.StoreName))
                throw new ArgumentException("StoreName is required.", nameof(req.StoreName));
            if (string.IsNullOrWhiteSpace(req.Currency))
                throw new ArgumentException("Currency is required.", nameof(req.Currency));
            if (string.IsNullOrWhiteSpace(req.Timezone))
                throw new ArgumentException("Timezone is required.", nameof(req.Timezone));

            var s = await _db.Set<GeneralSettings>().FirstAsync(x => x.Id == 1);

            s.StoreName = _sanitizer.Clean(req.StoreName) ?? "";
            s.Currency = _sanitizer.Clean(req.Currency) ?? "USD";
            s.Timezone = _sanitizer.Clean(req.Timezone) ?? "UTC";
            s.Slogan = _sanitizer.Clean(req.Slogan);
            s.ContactEmail = _sanitizer.CleanEmail(req.ContactEmail);
            s.ContactPhone = _sanitizer.CleanPhone(req.ContactPhone);
            s.Address = _sanitizer.Clean(req.Address);
            s.IsMaintenanceMode = req.IsMaintenanceMode;
            s.MetaTitle = _sanitizer.Clean(req.MetaTitle);
            s.MetaDescription = _sanitizer.Clean(req.MetaDescription);
            s.SupportEmail = _sanitizer.CleanEmail(req.SupportEmail);
            s.SupportPhone = _sanitizer.CleanPhone(req.SupportPhone);
            s.LogoUrl = _sanitizer.Clean(req.LogoUrl);
            s.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Map(s);
        }

        private static GeneralSettingsResponse Map(GeneralSettings s) => new()
        {
            StoreName = s.StoreName,
            Currency = s.Currency,
            Timezone = s.Timezone,
            Slogan = s.Slogan,
            ContactEmail = s.ContactEmail,
            ContactPhone = s.ContactPhone,
            Address = s.Address,
            LogoUrl = s.LogoUrl,
            IsMaintenanceMode = s.IsMaintenanceMode,
            MetaTitle = s.MetaTitle,
            MetaDescription = s.MetaDescription,
            SupportEmail = s.SupportEmail,
            SupportPhone = s.SupportPhone
        };
    }
}
