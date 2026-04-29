using Kullanici_Sepet_Islemleri.Models; // Kendi projenin model yolunu ekle
using System.Collections.Generic;

namespace Kullanici_Sepet_Islemleri.Services
{
    public interface IComputerService
    {
        List<Computer> GetAll();
        Computer GetById(int id);   
    }
}
