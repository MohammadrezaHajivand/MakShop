using MakShop.Domain.Core.Contract.Repository;
using MakShop.Domain.Core.Dto;
using MakShop.Infrastructure.EFCore.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MakShop.Infrastructure.EFCore.Repository;

public class CategoryRepository : ICategoryRepository
{
    private readonly ShopDbContext _context;
    public CategoryRepository(ShopDbContext context) => _context = context;

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        return await _context.Categories
            .Select(c => new CategoryDto { Id = c.Id, Name = c.Name })
            .ToListAsync();
    }
}


