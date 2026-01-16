
using Bilet4Madina.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Bilet4Madina.Models.Common;

namespace Bilet4Madina.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
      


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Team>Teams { get; set; }
    }
}
