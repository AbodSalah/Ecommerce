using DataEntity.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBase.Services.IServices
{
    public interface IPromotionPricingService
    {
        /// Computes discounted unit price for a product based on its active promotion (if any).
        /// If both DiscountAmount and DiscountPercentage exist, amount takes precedence.
        /// Floor at 0; round to 2 decimals.
        decimal GetDiscountedUnitPrice(Product product, DateTime nowUtc);
    }
}
