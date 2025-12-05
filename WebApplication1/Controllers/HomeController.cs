using MakShop.Domain.Core.Contract.AppService;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;


namespace WebApplication1.Controllers;

public class HomeController : Controller
{
    private readonly ICatalogAppService _catalogAppService;

    public HomeController(ICatalogAppService catalogAppService)
    {
        _catalogAppService = catalogAppService;
    }

    public async Task<IActionResult> Index()
    {
        var dto = await _catalogAppService.GetHomePageAsync();

        var vm = new HomeViewModel
        {
            Products = dto.Products,
            Categories = dto.Categories,
            WelcomeMessage = "به فروشگاه خوش آمدید!",
            IsUserLoggedIn = User.Identity?.IsAuthenticated ?? false
        };

        return View(vm);
    }

    public async Task<IActionResult> Category(int id)
    {
        var dto = await _catalogAppService.GetHomePageAsync();

        var vm = new HomeViewModel
        {
            Products = dto.Products.Where(p => p.Id == id).ToList(),
            Categories = dto.Categories,
            WelcomeMessage = $"محصولات دسته {id}",
            IsUserLoggedIn = User.Identity?.IsAuthenticated ?? false
        };

        return View("Index", vm);
    }
}


