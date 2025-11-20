using System;
using congestion.calculator.Core.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace congestion.calculator.Infrastructure.Presistence.Configurations
{
    public class TollIntervalConfiguration : IEntityTypeConfiguration<TollInterval>
    {
        public void Configure(EntityTypeBuilder<TollInterval> builder)
        {
            builder.ToTable("TollIntervals");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Start)
                   .IsRequired();

            builder.Property(t => t.End)
                   .IsRequired();

            builder.Property(t => t.Amount)
                   .IsRequired();

            builder.HasOne(t => t.City)
                   .WithMany()
                   .HasForeignKey(t => t.CityConfigId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}