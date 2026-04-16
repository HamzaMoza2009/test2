namespace Restaurant.Models
{
    public class Category
    {
        public int Id { get; set; } 
        public string CategoryName { get; set; } 

        public List<MenuItem> MenuItems { get; set; }
    }
}