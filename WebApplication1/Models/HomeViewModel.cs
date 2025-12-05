using MakShop.Domain.Core.Dto;

namespace WebApplication1.Models;

public class HomeViewModel
{
    public List<ProductListItemDto> Products { get; set; } = new();
    public List<CategoryDto> Categories { get; set; } = new();
    public string? WelcomeMessage { get; set; }
    public bool IsUserLoggedIn { get; set; }
}


