using DataEntity.Models;
using DataEntity.ViewModels;
using Microsoft.EntityFrameworkCore;
using ProjectBase.Services.IServices;

namespace ProjectBase.Services.Services
{
    public class Cartervice : ICartervice
    {
        private readonly ProjectBaseContext _context;

        public Cartervice(ProjectBaseContext context)
        {
            _context = context;
        }

        public async Task<bool> AddToCart(CartViewModel model, string userId)
        {
            var cartItem = new Cart
            {
                UserId = userId,
                ProductId = model.ProductId,
                Quantity = model.Quantity,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Cart.AddAsync(cartItem);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Cart>> GetCartItems(string userId)
        {
            return await _context.Cart
                .Where(c => c.UserId == userId)
                .Include(c => c.Product) 
                //.Include(c => c.ProductCategory) 
                .ToListAsync();
        }

    }
    }