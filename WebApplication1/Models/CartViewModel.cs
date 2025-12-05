namespace WebApplication1.Models;

public class CartViewModel
{
    public int CartId { get; set; }
    public int UserId { get; set; }
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal GrandTotal { get; set; }
}


