using MakShop.Domain.Core.Dto;

namespace WebApplication1.Models;

public class ProductDetailsViewModel
{
    public ProductDetailsDto Product { get; set; } = null!;

    public bool CanAddToCart => Product.Stock > 0;
}


