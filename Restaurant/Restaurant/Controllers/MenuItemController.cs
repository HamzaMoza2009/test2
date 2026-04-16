using Microsoft.AspNetCore.Mvc;
using Restaurant.Models;
using Restaurant.Repo;

namespace Restaurant.Controllers
{
    public class MenuItemController : Controller
    {
        private readonly MenuItemRepo _menuItemRepo;

        public MenuItemController(MenuItemRepo menuItemRepo)
        {
            _menuItemRepo = menuItemRepo;
        }

        public IActionResult Index()
        {
            var menuItems = _menuItemRepo.GetAll();
            return View(menuItems);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(MenuItem menuItem)
        {
            if (ModelState.IsValid)
            {
                _menuItemRepo.Add(menuItem);
                return RedirectToAction("Index");
            }
            return View(menuItem);
        }
    }
}

