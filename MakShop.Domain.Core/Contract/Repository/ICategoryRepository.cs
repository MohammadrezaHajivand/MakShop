using MakShop.Domain.Core.Dto;


namespace MakShop.Domain.Core.Contract.Repository;

public interface ICategoryRepository
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
}




