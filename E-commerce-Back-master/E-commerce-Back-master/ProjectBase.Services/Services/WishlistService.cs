using DataEntity.Models;
using DataEntity.ViewModels;
using ProjectBase.Services.IServices;
using Microsoft.EntityFrameworkCore;


namespace ProjectBase.Services.Services
{
    public class Wishlistervice : IWishlistervice
    {
        private readonly ProjectBaseContext _context;

        public Wishlistervice(ProjectBaseContext context)
        {
            _context = context;
        }

        public async Task<bool> AddToWishlist(WishlistViewModel model, string userId)
        {
            var wishlistItem = new Wishlist
            {
                UserId = userId,
                ProductId = model.ProductId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Wishlist.AddAsync(wishlistItem);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Wishlist>> GetWishlistItems(string userId)
        {
            return await _context.Wishlist
                .Where(w => w.UserId == userId)
                .Include(w => w.Product)
                .OrderByDescending(w => w.CreatedAt) 
                .ToListAsync();
        }

    }
}
