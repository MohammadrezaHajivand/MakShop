

namespace MakShop.Domain.Core.Dto;

public class HomePageDto
{
    public List<ProductListItemDto> Products { get; set; } = new();
    public List<CategoryDto> Categories { get; set; } = new();
}
