using System.ComponentModel.DataAnnotations;



namespace BikeShop.Models
    {
        public class Bike
        {
            public int Id { get; set; }

            [Required]
            public string Name { get; set; } = "";

        [Required]
        public string Brand { get; set; } = "";

       //     public string Category { get; set; } = "";

     

            public string Description { get; set; } = "";

        [Required]
        public decimal Price { get; set; }

         public string ImageUrl { get; set; } = "";
    }
    }



