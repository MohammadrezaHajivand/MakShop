using MakShop.Domain.Core.Contract.AppService;
using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Core.Dto;

namespace MakShop.Application.AppService;

public class ProductAppService : IProductAppService
{
    private readonly IProductService _productService;

    public ProductAppService(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<ProductDetailsDto?> GetProductDetailsAsync(int id)
    {
        return await _productService.GetProductDetailsAsync(id);
    }
}


