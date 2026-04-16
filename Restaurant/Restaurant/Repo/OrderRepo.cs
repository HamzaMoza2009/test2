using Restaurant.Models;

namespace Restaurant.Repo
{
    public class OrderRepo
    {
        public AppDbContext _context;

        public OrderRepo(AppDbContext context)
        {
            _context = context;
        }

        public List<Order> GetAll()
        {
            return _context.Orders.ToList();
        }

        public Order GetById(int id)
        {
            return _context.Orders.Find(id);
        }

        public void Add(Order order)
        {
            _context.Orders.Add(order);
            _context.SaveChanges();
        }
    }
}
