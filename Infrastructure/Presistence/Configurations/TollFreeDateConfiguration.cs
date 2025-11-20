using congestion.calculator.Core.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace congestion.calculator.Infrastructure.Presistence.Configurations
{
    public class TollFreeDateConfiguration : IEntityTypeConfiguration<TollFreeDate>
    {
        public void Configure(EntityTypeBuilder<TollFreeDate> builder)
        {
            builder.ToTable("TollFreeDates");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.Date)
                   .IsRequired();

            builder.HasOne(d => d.City)
                   .WithMany()
                   .HasForeignKey(d => d.CityConfigId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
