

namespace MakShop.Domain.Core.Dto;

public class ProductListItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
}


