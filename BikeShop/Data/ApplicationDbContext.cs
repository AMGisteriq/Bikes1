using BikeShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;


namespace BikeShop.Data
{
    

public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Bike> Bikes { get; set; }
    }

}

