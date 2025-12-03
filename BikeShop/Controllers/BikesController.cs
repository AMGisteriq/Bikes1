using System.Security.Cryptography.X509Certificates;
using BikeShop.Data;
using BikeShop.Models;
using Microsoft.AspNetCore.Mvc;



    namespace BikeShop.Controllers
    {
        public class BikesController : Controller
        {

        private readonly ApplicationDbContext _context;

        public BikesController(ApplicationDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
            {

            var bikes = _context.Bikes.ToList();

            return View(bikes);
            }

            public IActionResult Details(int id)
            {

                var bike = _context.Bikes.FirstOrDefault(b => b.Id == id);

            return View(bike);
            }
        }
    }


    


    










