
using MakShop.Domain.Core.Contract.AppService;
using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Core.Dto;

namespace MakShop.Application.AppService;

public class CatalogAppService : ICatalogAppService
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public CatalogAppService(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<HomePageDto> GetHomePageAsync()
    {
        var products = await _productService.GetAllProductsAsync();
        var categories = await _categoryService.GetAllCategoriesAsync();

        return new HomePageDto
        {
            Products = products.ToList(),
            Categories = categories.ToList()
        };
    }
}


