
using FoodMgmt.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FoodMgmt.Infracture.Context
{
    public class AppBDContext : DbContext
    {
        public AppBDContext(DbContextOptions<AppBDContext>option):base(option)
        {

        }
        public DbSet<Brand> Brand {get;set;}

        public DbSet<Product> Product {get;set; }

    }
}
