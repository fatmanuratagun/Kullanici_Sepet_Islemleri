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


        // Artý butonuna týklandýðýnda çalýþacak metod
        public IActionResult MiktarArttir(int id)
        {
            // 1. Gerçek sepet listemizi _cartService üzerinden getiriyoruz
            var sepet = _cartService.GetCart();

            // 2. Sepetin içinden gönderilen ID'ye ait ürünü buluyoruz
            // (Not: Eðer modelinde ürünün ID'si 'Id' deðil de 'Computer.Id' ise burayý ona göre x.Computer.Id yapmalýsýn)
            var sepetUrunu = sepet.FirstOrDefault(x => x.Id == id);

            if (sepetUrunu != null)
            {
                // 3. Sadece listedeki o ürünün miktarýný 1 arttýr
                sepetUrunu.Quantity++;
            }

            // 4. Ýþlem bitince sepet sayfasýna (Cart) geri dön
            return RedirectToAction("Cart");
        }

        // Eksi butonuna týklandýðýnda çalýþacak metod
        public IActionResult MiktarAzalt(int id)
        {
            // 1. Gerçek sepet listemizi getiriyoruz
            var sepet = _cartService.GetCart();
            var sepetUrunu = sepet.FirstOrDefault(x => x.Id == id);

            if (sepetUrunu != null)
            {
                // 2. Eðer miktar 1'den büyükse 1 azalt
                if (sepetUrunu.Quantity > 1)
                {
                    sepetUrunu.Quantity--;
                }
                // 3. Eðer miktar zaten 1 ise ve eksiye basýldýysa, aþaðýda yazdýðýn hazýr silme servisini kullan!
                else
                {
                    var computer = _computerService.GetById(id);
                    if (computer != null)
                    {
                        _cartService.DeleteCart(computer);
                    }
                }
            }

            // 4. Sayfayý yenile
            return RedirectToAction("Cart");
        }

        [HttpPost]
        public IActionResult DeleteToCart(int id)
        {
            var computer = _computerService.GetById(id);
            if (computer != null)
            {
                _cartService.DeleteCart(computer);
            }
            return RedirectToAction("Cart");
        }

    }
}
