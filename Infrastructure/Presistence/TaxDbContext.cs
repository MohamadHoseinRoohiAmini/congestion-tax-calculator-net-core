using congestion.calculator.Core.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace congestion.calculator.Infrastructure.Presistence
{
    public class TaxDbContext : DbContext
    {
        public DbSet<CityConfig> Cities => Set<CityConfig>();
        public DbSet<TollInterval> TollIntervals => Set<TollInterval>();
        public DbSet<TollFreeDate> TollFreeDates => Set<TollFreeDate>();
        public DbSet<VehicleTypeConfig> VehicleTypeConfigs => Set<VehicleTypeConfig>();

        public TaxDbContext(DbContextOptions<TaxDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
