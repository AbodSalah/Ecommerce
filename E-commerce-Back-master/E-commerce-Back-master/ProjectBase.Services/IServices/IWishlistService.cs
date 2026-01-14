using DataEntity.Models;
using DataEntity.ViewModels;

namespace ProjectBase.Services.IServices
{
    public interface IWishlistervice
    {
        Task<bool> AddToWishlist(WishlistViewModel model, string userId);
        Task<List<Wishlist>> GetWishlistItems(string userId);
    }
}
