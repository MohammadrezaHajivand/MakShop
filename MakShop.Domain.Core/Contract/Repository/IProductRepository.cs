using MakShop.Domain.Core.Dto;
using MakShop.Domain.Core.Entities;

namespace MakShop.Domain.Core.Contract.Repository;

public interface IProductRepository
{
    Task<IEnumerable<ProductListItemDto>> GetAllAsync();
    Task<ProductDetailsDto?> GetByIdAsync(int id);
    Task<IEnumerable<ProductListItemDto>> GetByCategoryAsync(int categoryId);
}




