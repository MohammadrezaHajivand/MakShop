using MakShop.Domain.Core.Contract.AppService;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class ProductController : Controller
{
    private readonly IProductAppService _productAppService;

    public ProductController(IProductAppService productAppService)
    {
        _productAppService = productAppService;
    }

    public async Task<IActionResult> Details(int id)
    {
        var dto = await _productAppService.GetProductDetailsAsync(id);
        if (dto == null)
            return NotFound();

        var vm = new ProductDetailsViewModel
        {
            Product = dto
        };

        return View(vm);
    }


}
