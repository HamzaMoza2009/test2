using Restaurant.Models;

namespace Restaurant.Repo
{
    public class MenuItemRepo
    {
        public AppDbContext _context;

        public MenuItemRepo(AppDbContext context)
        {
            _context = context;
        }

        public List<MenuItem> GetAll() 
        {
            return _context.MenuItems.ToList();
        }

        public MenuItem GetById(int id) 
        {
            return _context.MenuItems.Find(id);
        }

        public void Add(MenuItem menuItem)
        {
            _context.MenuItems.Add(menuItem);
            _context.SaveChanges();
        }
    }
}
