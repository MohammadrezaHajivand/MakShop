using MakShop.Domain.Core.Dto;


namespace MakShop.Domain.Core.Contract.Repository;

public interface ICartRepository
{
    Task<CartDto?> GetCartByUserIdAsync(int userId);
    Task AddItemAsync(int userId, int productId, int quantity);
    Task RemoveItemAsync(int userId, int productId);
    Task UpdateQuantityAsync(int userId, int productId, int quantity);
    Task ClearCartAsync(int userId);
}
