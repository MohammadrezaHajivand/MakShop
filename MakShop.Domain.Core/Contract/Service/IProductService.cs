

using MakShop.Domain.Core.Dto;

namespace MakShop.Domain.Core.Contract.Service;

public interface IProductService
{
    Task<IEnumerable<ProductListItemDto>> GetAllProductsAsync();
    Task<ProductDetailsDto?> GetProductDetailsAsync(int id);
    Task<IEnumerable<ProductListItemDto>> GetProductsByCategoryAsync(int categoryId);
}


