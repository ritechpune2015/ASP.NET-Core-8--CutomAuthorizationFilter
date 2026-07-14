using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace CutomAuthorizationFilter.Models
{
    public class CompanyContext:DbContext
    {
        public CompanyContext(DbContextOptions<CompanyContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasData(
                new Product()
                {
                ProductID = 121,
                ProductName="Mouse",
                MfgName="Intex",
                Price=450
                },
                   new Product()
                   {
                       ProductID = 122,
                       ProductName = "Keyboard",
                       MfgName = "Logitech",
                       Price = 550
                   },
                   new Product()
                   {
                       ProductID = 123,
                       ProductName = "Monitor",
                       MfgName = "LG",
                       Price = 2500
                   },
                   new Product()
                   {
                       ProductID = 124,
                       ProductName = "Web Cam",
                       MfgName = "Sony",
                       Price = 56500
                   }
             );

            modelBuilder.Entity<User>().HasData(
                 new User()
                 {
                     FirstName = "Amol",
                     LastName = "Devarde",
                     Address = "Akurdi Main Road",
                     EmailID = "amol@hotmail.com",
                     MobileNo = "9878789898",
                     Password = "abcd",
                     UserID=1
                 }
                );

        }
        public DbSet<Product> Products { get; set; }
        public DbSet<User>  Users { get; set; }
    }
}
