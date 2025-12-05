using MakShop.Domain.Core.Dto;


namespace MakShop.Domain.Core.Contract.Service;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
}
