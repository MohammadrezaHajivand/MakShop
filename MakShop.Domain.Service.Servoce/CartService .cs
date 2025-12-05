using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Core.Entities;

namespace MakShop.Domain.Service.Servoce;

public class CartService : ICartService
{
    private readonly ShopDbContext _context;

    public CartService(ShopDbContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetCartByUserIdAsync(int userId)
    {
        return await _context.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);
    }

    public async Task AddItemAsync(CartItem item)
    {
        await _context.CartItems.AddAsync(item);
    }

    public async Task RemoveItemAsync(int itemId)
    {
        var item = await _context.CartItems.FindAsync(itemId);
        if (item != null)
            _context.CartItems.Remove(item);
    }

    public async Task UpdateItemAsync(CartItem item)
    {
        _context.CartItems.Update(item);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}


