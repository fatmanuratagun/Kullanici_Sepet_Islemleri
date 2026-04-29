using Microsoft.AspNetCore.Http; // Session işlemleri için gerekli
using System.Text.Json; // JSON çevirileri için gerekli
using Kullanici_Sepet_Islemleri.Models; // Kendi Computer ve CartItem modellerimiz
using System.Collections.Generic;
using System.Linq;

namespace Kullanici_Sepet_Islemleri.Services
{
    public class CartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartKey = "Cart";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        // 1. GETCART METODUNU GÜNCELLE
        public List<CartItem> GetCart()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var json = session.GetString(CartKey);

            if (string.IsNullOrEmpty(json)) return new List<CartItem>();

            // Tercümanın büyük/küçük harf hatası yapmasını engelliyoruz
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<CartItem>>(json, options);
        }

        // 2. ADDTOCART İÇİNDEKİ KONTROLÜ KONTROL ET
        public void AddToCart(Computer computer)
        {
            var cart = GetCart();

            // ÖNEMLİ: 'item.Computer.Id' kısmının senin modelinle tam eşleştiğinden emin ol
            var item = cart.FirstOrDefault(i => i.Computer.Id == computer.Id);

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem { Computer = computer, Quantity = 1 });
            }

            SaveCart(cart);
        }

        public void SaveCart(List<CartItem> cart)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var json = JsonSerializer.Serialize(cart);
            session.SetString(CartKey, json);
        }

        public void DeleteCart(Computer computer)
        {
            var cart = GetCart(); 
            var item = cart.FirstOrDefault(x => x.Computer.Id == computer.Id);

            if (item != null)
            {
                cart.Remove(item); 
                SaveCart(cart);   
            }
        }
        public int CountChart()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var json = session.GetString(CartKey);

            return string.IsNullOrEmpty(json) ? 0 : JsonSerializer.Deserialize<List<CartItem>>(json).Sum(x => x.Quantity);
        }

    }
}
