using MakShop.Domain.Core.Contract.Repository;
using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Core.Dto;

namespace MakShop.Domain.Service.Servoce;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductListItemDto>> GetAllProductsAsync()
        => await _repo.GetAllAsync();

    public async Task<ProductDetailsDto?> GetProductDetailsAsync(int id)
        => await _repo.GetByIdAsync(id);

    public async Task<IEnumerable<ProductListItemDto>> GetProductsByCategoryAsync(int categoryId)
        => await _repo.GetByCategoryAsync(categoryId);
}


