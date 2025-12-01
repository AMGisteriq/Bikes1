using Microsoft.AspNetCore.Mvc;
using BikeShop.Models;

namespace BikeShop.Controllers
{
    public class AccessoriesController : Controller
    {
        public IActionResult Index()
        {
            var accessories = new List<Accessory>
            {
                new Accessory { Id = 1, Name = "Светлини (LED)", Price = 25 },
                new Accessory { Id = 2, Name = "Звънец", Price = 5 },
                new Accessory { Id = 3, Name = "Поставка за бутилка", Price = 12 },
                new Accessory { Id = 4, Name = "Багажник", Price = 45 },
                new Accessory { Id = 5, Name = "Стойка за телефон", Price = 20 },
                new Accessory { Id = 6, Name = "Калобрани", Price = 18 },
                new Accessory { Id = 7, Name = "Катинар", Price = 15 },
                new Accessory { Id = 8, Name = "GPS тракер", Price = 60 }
            };

            return View(accessories);
        }
    }
}
