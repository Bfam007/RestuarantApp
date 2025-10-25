using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestuarantApp.Models;

namespace RestuarantApp.Controllers
{
    public class FoodMenusController : Controller
    {
        // GET: FoodMenusController
        public ActionResult Index()
        {
            var menus = FoodMenu.foodMenus;
            return View(menus);
        }

        // GET: FoodMenusController/Details/5
        public ActionResult Details(int id)
        {
            var menu = FoodMenu.foodMenus.FirstOrDefault(x => x.Id == id);
            return View(menu);
        }

        // GET: FoodMenusController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FoodMenusController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoodMenu foodMenu)
        {
            try
            {
                foodMenu.Id = FoodMenu.foodMenus.Count + 1;
                FoodMenu.foodMenus.Add(foodMenu);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FoodMenusController/Edit/5
        public ActionResult Edit(int id)
        {
            var foodMenu = FoodMenu.foodMenus.FirstOrDefault(x =>x.Id == id);
            return View(foodMenu);
        }

        // POST: FoodMenusController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, FoodMenu foodMenu)
        {
            try
            {
                var menu = FoodMenu.foodMenus.FirstOrDefault(x => x.Id == id);
                menu.Name = foodMenu.Name;
                menu.Description = foodMenu.Description;
                menu.Category = foodMenu.Category;
                menu.Price = foodMenu.Price;
                menu.IsAvailable = foodMenu.IsAvailable;
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FoodMenusController/Delete/5
        public ActionResult Delete(int id)
        {
            var foodMenu = FoodMenu.foodMenus.FirstOrDefault(x =>x.Id == id);
            return View(foodMenu);
        }

        // POST: FoodMenusController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, FoodMenu foodMenu)
        {
            try
            {
                var menu = FoodMenu.foodMenus.FirstOrDefault(x =>x.Id == id);
                FoodMenu.foodMenus.Remove(menu);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
