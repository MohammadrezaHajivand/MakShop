using MakShop.Domain.Core.Entities;


namespace MakShop.Domain.Core.Contract.Service;

public interface ICartService
{
    Task<Cart?> GetCartByUserIdAsync(int userId);
    Task AddItemAsync(CartItem item);
    Task RemoveItemAsync(int itemId);
    Task UpdateItemAsync(CartItem item);
    Task SaveChangesAsync();
}
