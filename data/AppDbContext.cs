using Microsoft.EntityFrameworkCore;   // call EntityFrameWork 

using mini_store.Models;

namespace mini_store.Data
{
    public class AppDbContext:DbContext // EntityFramework
    {
            public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
            {

            }


        public DbSet<Product> Product{get;set;}
         public DbSet<Items> Items{get;set;}
         public DbSet<Categories> Categories{get;set;}
         public DbSet<Image> Images {get;set;}



    }


}