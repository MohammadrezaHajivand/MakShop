
namespace MakShop.Domain.Core.Dto;

public class ProductDetailsDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string ShortDescription { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}


