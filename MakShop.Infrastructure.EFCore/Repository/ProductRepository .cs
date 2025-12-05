using MakShop.Domain.Core.Contract.Repository;
using MakShop.Domain.Core.Dto;
using MakShop.Infrastructure.EFCore.Persistence;
using Microsoft.EntityFrameworkCore;


namespace MakShop.Infrastructure.EFCore.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ShopDbContext _context;
    public ProductRepository(ShopDbContext context) => _context = context;

    public async Task<IEnumerable<ProductListItemDto>> GetAllAsync()
    {
        return await _context.Products
            .Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Price = p.Price,
                ImageUrl = p.ImageUrl
            }).ToListAsync();
    }

    public async Task<ProductDetailsDto?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductDetailsDto
            {
                Id = p.Id,
                Title = p.Title,
                ShortDescription = p.ShortDescription,
                Price = p.Price,
                Stock = p.Stock,
                ImageUrl = p.ImageUrl
            }).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ProductListItemDto>> GetByCategoryAsync(int categoryId)
    {
        return await _context.Products
            .Where(p => p.CategoryId == categoryId)
            .Select(p => new ProductListItemDto
            {
                Id = p.Id,
                Title = p.Title,
                Price = p.Price,
                ImageUrl = p.ImageUrl
            }).ToListAsync();
    }
}


