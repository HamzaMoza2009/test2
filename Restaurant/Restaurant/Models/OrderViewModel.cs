using Restaurant.Models;
 public class OrderViewModel
 {
    public int Quantity { get; set; }
    public int MenuItemId { get; set; }
    public List<MenuItem> MenuItemsList { get; set; }
 }
