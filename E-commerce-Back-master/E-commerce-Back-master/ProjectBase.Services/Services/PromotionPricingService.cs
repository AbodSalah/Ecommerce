using System;
using DataEntity.Models;
using ProjectBase.Services.IServices;

namespace ProjectBase.Services.Services
{
    public class PromotionPricingService : IPromotionPricingService
    {
        private const int STATUS_ACTIVE = 1;

        public decimal GetDiscountedUnitPrice(Product product, DateTime nowUtc)
        {
            var price = product.OriginalPrice;
            var promo = product.Promotion;
            if (promo == null) return Round2(price);

            var active =
                promo.Status == STATUS_ACTIVE &&
                (promo.StartDate == null || promo.StartDate <= nowUtc) &&
                (promo.EndDate == null || promo.EndDate >= nowUtc);

            if (!active) return Round2(price);

            if (promo.DiscountAmount.HasValue)
            {
                price = Math.Max(0, price - promo.DiscountAmount.Value);
            }
            else if (promo.DiscountPercentage.HasValue)
            {
                var factor = (100m - promo.DiscountPercentage.Value) / 100m;
                price = price * factor;
            }

            return Round2(price);
        }

        private static decimal Round2(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);
    }
}
