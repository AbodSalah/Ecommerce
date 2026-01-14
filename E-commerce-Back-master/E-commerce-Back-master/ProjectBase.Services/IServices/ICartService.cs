using DataEntity.Models;
using DataEntity.ViewModels;

namespace ProjectBase.Services.IServices
{
    public interface ICartervice
    {
        Task<bool> AddToCart(CartViewModel model, string userId);
        Task<List<Cart>> GetCartItems(string userId); 
    }
}