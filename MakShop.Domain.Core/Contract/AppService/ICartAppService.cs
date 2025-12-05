

using MakShop.Domain.Core.Dto;

namespace MakShop.Domain.Core.Contract.AppService;

public interface ICartAppService
{
    Task<CartDto> GetCartAsync(int userId);
    Task AddToCartAsync(int userId, int productId, int quantity);
    Task RemoveFromCartAsync(int userId, int productId);
    Task ClearCartAsync(int userId);
}




