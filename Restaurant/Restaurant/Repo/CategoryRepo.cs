using Restaurant.Models;

namespace Restaurant.Repo
{
    public class CategoryRepo : ICategory
    {
        public AppDbContext _context;

        public CategoryRepo(AppDbContext context)
        {
            _context = context;
        }

        public List<Category> GetAll()
        {
            return _context.Categorys.ToList();
        }

        public Category GetById(int id)
        {
            return _context.Categorys.Find(id);
        }

        public void Add(Category category)
        {
            _context.Categorys.Add(category);
            _context.SaveChanges();
        }
    }
}
