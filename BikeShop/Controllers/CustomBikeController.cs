using Microsoft.AspNetCore.Mvc;
using BikeShop.Models;
using System.Reflection.Emit;

namespace BikeShop.Controllers
{
    public class CustomBikeController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(CustomBike bike)
        {
            if (ModelState.IsValid)
            {
                bike.Price = CalculatePrice(bike);
                return View("Result", bike);
            }

            return View(bike);
        }

        private decimal CalculatePrice(CustomBike bike)
        {
            decimal price = 500; 

            if (bike.FrameType == "Карбон") price += 300;
            if (bike.WheelSize == "29\"") price += 100;
            if (bike.GearType == "SRAM") price += 150;

            return price;
        }
    }
}

