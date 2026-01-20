using Microsoft.EntityFrameworkCore;
using NetCoreAI.Project1_ApiDemo.Entites;

namespace NetCoreAI.Project1_ApiDemo.Context

{
    public class ApiContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("kendi adresimiz");
        }
       public DbSet<Customer> Customers { get; set; }

    }
}
