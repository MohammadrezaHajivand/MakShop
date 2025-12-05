
using MakShop.Domain.Core.Dto;

namespace MakShop.Domain.Core.Contract.AppService;

public interface IProductAppService
{
    Task<ProductDetailsDto?> GetProductDetailsAsync(int id);
}
