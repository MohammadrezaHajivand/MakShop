using MakShop.Domain.Core.Contract.AppService;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class CartController : Controller
{
    private readonly ICartAppService _cartAppService;

    public CartController(ICartAppService cartAppService)
    {
        _cartAppService = cartAppService;
    }

    // namayeshe sabad 
    public async Task<IActionResult> Index(int userId)
    {
        var cartDto = await _cartAppService.GetCartAsync(userId);

        var vm = new CartViewModel
        {
            CartId = cartDto.CartId,
            UserId = cartDto.UserId,
            GrandTotal = cartDto.GrandTotal,
            Items = cartDto.Items.Select(i => new CartItemViewModel
            {
                ProductId = i.ProductId,
                ProductTitle = i.ProductTitle,
                ImageUrl = i.ImageUrl,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                TotalPrice = i.TotalPrice
            }).ToList()
        };

        return View(vm);
    }

    // afzodan mahsol be sabad
    [HttpPost]
    public async Task<IActionResult> AddToCart(int userId, int productId, int quantity)
    {
        await _cartAppService.AddToCartAsync(userId, productId, quantity);
        return RedirectToAction("Index", new { userId });
    }

    // remove kardn mahsol az sabad
    [HttpPost]
    public async Task<IActionResult> RemoveFromCart(int userId, int productId)
    {
        await _cartAppService.RemoveFromCartAsync(userId, productId);
        return RedirectToAction("Index", new { userId });
    }

    // pak kardn kole mahsola z sabad dar sorate nahaei shodn kharid
    [HttpPost]
    public async Task<IActionResult> ClearCart(int userId)
    {
        await _cartAppService.ClearCartAsync(userId);
        return RedirectToAction("Index", new { userId });
    }
}


