using congestion.calculator.Core.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace congestion.calculator.Infrastructure.Presistence.Configurations
{
    public class VehicleTypeConfigConfiguration : IEntityTypeConfiguration<VehicleTypeConfig>
    {
        public void Configure(EntityTypeBuilder<VehicleTypeConfig> builder)
        {
            builder.ToTable("VehicleTypeConfigs");

            builder.HasKey(v => v.Id);

            builder.Property(v => v.VehicleType)
                   .IsRequired();

            builder.Property(v => v.IsTollFree)
                   .IsRequired();

            builder.HasOne(v => v.City)
                   .WithMany()
                   .HasForeignKey(v => v.CityConfigId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}