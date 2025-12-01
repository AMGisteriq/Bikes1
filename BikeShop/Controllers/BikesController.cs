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



            //var bikes = new List<Bike>
            //       {
            //new Bike { 
            //    Id = 1, 
            //    Name = "Cube Attention", 
            //    Brand = "Cube", 
            //    Category = "Планински", 
            //    Price = 1899, 
            //    Description = "Много здрав планински велосипед.", 
            //    ImageUrl = "/images/7F764F63C05A47BD861E6BAB8F8797B5.jpg cube.jpg"
            //},
            //new Bike { 
            //    Id = 2, 
            //    Name = "Scott Gambler", 
            //    Brand = "Scott", 
            //    Category = "Шосеен", 
            //    Price = 2499, 
            //    Description = "Лек шосеен велосипед с алуминиева рамка.", 
            //    ImageUrl = "/images/scott.jpg"
            //},
            //new Bike {
            //    Id = 3,
            //    Name = "Specialized Rockhopper",
            //    Brand = "Specialized", 
            //    Category = "Планински", 
            //    Price = 2199,
            //    Description = "Идеален за приключения извън пътя.",
            //    ImageUrl = "/images/specialized.jpg" },

            //new Bike {
            //    Id = 4,
            //    Name = "Trek Marlin",
            //    Brand = "Trek", 
            //    Category = "Шосеен",
            //    Price = 2799, 
            //    Description = "Комфортен шосеен велосипед за дълги разстояния.",
            //    ImageUrl = "/images/trekmarlin.jpg" }
            //};

            return View(bikes);
            }

            public IActionResult Details(int id)
            {

            //var bikes = new List<Bike>
            //        {
            //            new Bike { Id = 1, Name = "Cube Attention", Brand = "Cube", Category = "Планински", Price = 1899, Description = "Много здрав планински велосипед.", ImageUrl = "/images/detsko-kolelo-s-pedali-challenge-18-byox.jpg" },
            //            new Bike { Id = 2, Name = "Scott Speedster", Brand = "Scott", Category = "Шосеен", Price = 2499, Description = "Лек шосеен велосипед с алуминиева рамка.", ImageUrl = "/images/scott.jpg" },
            //            new Bike { Id = 3, Name = "Specialized Rockhopper", Brand = "Specialized", Category = "Планински", Price = 2199, Description = "Идеален за приключения извън пътя.", ImageUrl = "/images/specialized.jpg" },
            //            new Bike { Id = 4, Name = "Trek Domane", Brand = "Trek", Category = "Шосеен", Price = 2799, Description = "Комфортен шосеен велосипед за дълги разстояния.", ImageUrl = "/images/trek.jpg" }
            //        };
            //var bike = bikes.FirstOrDefault(b => b.Id == id);
            //    if (bike == null)
            //        return NotFound();

                return View();
            }
        }
    }


    


    










