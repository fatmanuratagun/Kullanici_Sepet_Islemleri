using Microsoft.AspNetCore.Mvc;
using Kullanici_Sepet_Islemleri.Models;
using Kullanici_Sepet_Islemleri.Services; 

namespace Kullanici_Sepet_Islemleri.Controllers
{
    public class HomeController : Controller
    {
        private readonly IComputerService _computerService;
        private readonly CartService _cartService;

        public HomeController(IComputerService computerService, CartService cartService)
        {
            _computerService = computerService;
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            ViewData["Count"] = _cartService.CountChart();

            var computers = _computerService.GetAll();
            return View(computers);
        }

        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            var computer = _computerService.GetById(id);

            if (computer != null)
            {
                _cartService.AddToCart(computer);
            }

            return RedirectToAction("Index");
        }

        public IActionResult Cart()
        {
            var cartItems = _cartService.GetCart();
            return View(cartItems);
        }

        [HttpPost]
        public IActionResult DeleteToCart(int id)
        {
            var computer = _computerService.GetById(id);
            if (computer != null)
            {
                _cartService.DeleteCart(computer);
            }
            return RedirectToAction("Index");
        }
    }
}
