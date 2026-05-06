using Kullanici_Sepet_Islemleri.Models; // Kendi projenin model yolunu ekle
using System.Collections.Generic;
using System.Linq;

namespace Kullanici_Sepet_Islemleri.Services
{
    public class ComputerService : IComputerService
    {
        private List<Computer> _computers = new()
        {
            new Computer { Id = 1, Name = "Acer Nitro 5", Description = "i5, 8GB RAM, 1TB SSD", Price = 34000, ImageUrl = "/Images/Acer_Nitro5_3.png" },
            new Computer { Id = 2, Name = "HP Victus 16", Description = "i7, 16GB RAM, 512GB SSD", Price = 36000, ImageUrl = "/Images/images.jpg" },
            new Computer { Id = 3, Name = "MacBook Air", Description = "M2, 8GB RAM, 256GB SSD", Price = 40000, ImageUrl = "/Images/2364626-cover.jpg" },
            new Computer { Id = 4, Name = "Lenovo Thinkpad", Description = "i7, 16GB RAM, 512GB SSD", Price = 60000, ImageUrl = "/Images/Lenovo_Thinkpad.png" },
            
         
        };

        public List<Computer> GetAll() => _computers;
        public Computer GetById(int id) => _computers.FirstOrDefault(c => c.Id == id);


    }
}
