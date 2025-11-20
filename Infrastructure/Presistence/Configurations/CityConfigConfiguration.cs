using congestion.calculator.Core.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace congestion.calculator.Infrastructure.Presistence.Configurations
{
    public class CityConfigConfiguration : IEntityTypeConfiguration<CityConfig>
    {
        public void Configure(EntityTypeBuilder<CityConfig> builder)
        {
            builder.ToTable("CityConfigs");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.IsWeekendTollFree)
                   .IsRequired();

            builder.Property(c => c.IsJulyTollFree)
                   .IsRequired();

            builder.Property(c => c.DailyCap)
                   .IsRequired();

            builder.Property(c => c.Year)
                   .IsRequired();
        }
    }
}
