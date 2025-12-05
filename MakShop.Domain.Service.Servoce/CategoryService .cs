using MakShop.Domain.Core.Contract.Repository;
using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Core.Dto;

namespace MakShop.Domain.Service.Servoce;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        => await _repo.GetAllAsync();
}


