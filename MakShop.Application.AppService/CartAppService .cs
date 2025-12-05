using MakShop.Domain.Core.Contract.AppService;
using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Core.Dto;
using MakShop.Domain.Core.Entities;

namespace MakShop.Application.AppService;

public class CartAppService : ICartAppService
{
    private readonly ICartService _cartService;

    public CartAppService(ICartService cartService)
    {
        _cartService = cartService;
    }

    public async Task<CartDto> GetCartAsync(int userId)
    {
        var cart = await _cartService.GetCartByUserIdAsync(userId);
        if (cart == null)
        {
            return new CartDto
            {
                CartId = 0,
                UserId = userId,
                Items = new List<CartItemDto>()
            };
        }

        return new CartDto
        {
            CartId = cart.Id,
            UserId = cart.UserId,
            Items = cart.Items.Select(i => new CartItemDto
            {
                ProductId = i.ProductId,
                ProductTitle = i.Product.Title,
                ImageUrl = i.Product.ImageUrl,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }

    public async Task AddToCartAsync(int userId, int productId, int quantity)
    {
        var cart = await _cartService.GetCartByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _cartService.AddItemAsync(new CartItem
            {
                Cart = cart,
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = 0 
            });
        }
        else
        {
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                await _cartService.UpdateItemAsync(existingItem);
            }
            else
            {
                await _cartService.AddItemAsync(new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = 0
                });
            }
        }

        await _cartService.SaveChangesAsync();
    }

    public async Task RemoveFromCartAsync(int userId, int productId)
    {
        var cart = await _cartService.GetCartByUserIdAsync(userId);
        if (cart == null) return;

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item != null)
        {
            await _cartService.RemoveItemAsync(item.Id);
            await _cartService.SaveChangesAsync();
        }
    }

    public async Task ClearCartAsync(int userId)
    {
        var cart = await _cartService.GetCartByUserIdAsync(userId);
        if (cart == null) return;

        foreach (var item in cart.Items.ToList())
        {
            await _cartService.RemoveItemAsync(item.Id);
        }

        await _cartService.SaveChangesAsync();
    }
}


