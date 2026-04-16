using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Repo;

namespace Restaurant.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderRepo _orderRepo;
        private readonly MenuItemRepo _menuItemRepo;

        public OrderController(OrderRepo orderRepo, MenuItemRepo menuItemRepo)
        {
            _orderRepo = orderRepo;
            _menuItemRepo = menuItemRepo;
        }

        public IActionResult Index()
        {
            var orders = _orderRepo.GetAll(); 
            return View(orders);              
        }

        public IActionResult Create()
        {
            var viewModel = new OrderViewModel();

            viewModel.MenuItemsList = _menuItemRepo.GetAll();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Create(OrderViewModel viewModel)
        {
            var newOrder = new Order
            {
                Quantity = viewModel.Quantity,
                MenuItemId = viewModel.MenuItemId,
                OrderDate = DateTime.Now 
            };

            _orderRepo.Add(newOrder); 
            return RedirectToAction("Index");
        }
    }
}
    

