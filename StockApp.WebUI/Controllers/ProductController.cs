using Microsoft.AspNetCore.Mvc;
using StockApp.Business;
using StockApp.Entities;

namespace StockApp.WebUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductManager _manager = new();

        public IActionResult Index()
        {
            var products = _manager.GetAll();
            return View(products);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(string name, int quantity, int categoryId)
        {
            _manager.Add(new Product
            {
                Name = name,
                Quantity = quantity,
                CategoryId = categoryId
            });
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            _manager.Delete(id);
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var product = _manager.GetAll().FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpPost]
        public IActionResult Update(int id, string name, int quantity, int categoryId)
        {
            var product = new Product
            {
                Id = id,
                Name = name,
                Quantity = quantity,
                CategoryId = categoryId
            };
            _manager.Update(product);
            return RedirectToAction("Index");
        }

        public IActionResult Detail(int id)
        {
            var product = _manager.GetAll().FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
