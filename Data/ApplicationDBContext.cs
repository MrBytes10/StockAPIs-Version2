// B:\mytestProjects\MyStockAPIs\Data\ApplicationDBContext.cs

using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using MyStockAPIs.Models;

namespace MyStockAPIs.Data
{
    public class ApplicationDBContext : DbContext
    {
       
        public ApplicationDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
        }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> Comments { get; set; }
        //public DbSet<HealthFacility> HealthFacilities { get; set; }
        public DbSet<ABServiceProvider> ABServiceProviders { get; set; }

    }
}
    

