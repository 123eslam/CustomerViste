using Microsoft.EntityFrameworkCore;
using VisitApp.Models;

namespace VisitApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<VisitImage> VisitImages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Eslam", Phone = "01221357713", Address = "Cairo" },
            new Customer { Id = 2, Name = "Mohamed", Phone = "01221357715", Address = "Cairo" }
        );
    }
    }
}
