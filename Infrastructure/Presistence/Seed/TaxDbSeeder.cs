using congestion.calculator.Core.Core.Domain.Entities;
using congestion.calculator.Core.Core.Domain.Enums;
using System;
using System.Linq;

namespace congestion.calculator.Infrastructure.Presistence.Seed
{
    public static class TaxDbSeeder
    {
        public static void Seed(TaxDbContext context)
        {
            if (context.Cities.Any())
                return;

            var city = new CityConfig
            {
                Name = "Gothenburg",
                IsWeekendTollFree = true,
                IsJulyTollFree = true,
                DailyCap = 60,
                Year = 2013
            };
            context.Cities.Add(city);
            context.SaveChanges();

            // Toll intervals
            var intervals = new[]
            {
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(6, 0, 0),  End = new TimeSpan(6, 29, 59), Amount = 8  },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(6, 30, 0), End = new TimeSpan(6, 59, 59), Amount = 13 },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(7, 0, 0),  End = new TimeSpan(7, 59, 59), Amount = 18 },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(8, 0, 0),  End = new TimeSpan(8, 29, 59), Amount = 13 },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(8, 30, 0), End = new TimeSpan(14, 59, 59), Amount = 8  },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(15, 0, 0), End = new TimeSpan(15, 29, 59), Amount = 13 },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(15, 30, 0),End = new TimeSpan(16, 59, 59), Amount = 18 },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(17, 0, 0), End = new TimeSpan(17, 59, 59), Amount = 13 },
                new TollInterval { CityConfigId = city.Id, Start = new TimeSpan(18, 0, 0), End = new TimeSpan(18, 29, 59), Amount = 8  },
            };
            context.TollIntervals.AddRange(intervals);

            var tollFreeDates = new[]
            {
                new DateTime(2013, 1, 1), new DateTime(2013, 3, 28),
                new DateTime(2013, 3, 29), new DateTime(2013, 4, 1),
                new DateTime(2013, 4, 30), new DateTime(2013, 5, 1),
                new DateTime(2013, 5, 8), new DateTime(2013, 5, 9),
                new DateTime(2013, 6, 5), new DateTime(2013, 6, 6),
                new DateTime(2013, 6, 21), new DateTime(2013, 11, 1),
                new DateTime(2013, 12, 24), new DateTime(2013, 12, 25),
                new DateTime(2013, 12, 26), new DateTime(2013, 12, 31)
            }
            .Select(d => new TollFreeDate { CityConfigId = city.Id, Date = d });

            context.TollFreeDates.AddRange(tollFreeDates);

            var vehicles = new[]
            {
                new VehicleTypeConfig { CityConfigId = city.Id, VehicleType = VehicleType.Emergency,  IsTollFree = true },
                new VehicleTypeConfig { CityConfigId = city.Id, VehicleType = VehicleType.Bus,        IsTollFree = true },
                new VehicleTypeConfig { CityConfigId = city.Id, VehicleType = VehicleType.Diplomat,   IsTollFree = true },
                new VehicleTypeConfig { CityConfigId = city.Id, VehicleType = VehicleType.Motorcycle, IsTollFree = true },
                new VehicleTypeConfig { CityConfigId = city.Id, VehicleType = VehicleType.Military,   IsTollFree = true },
                new VehicleTypeConfig { CityConfigId = city.Id, VehicleType = VehicleType.Foreign,    IsTollFree = true },
                new VehicleTypeConfig { CityConfigId = city.Id, VehicleType = VehicleType.Car,        IsTollFree = false },
            };
            context.VehicleTypeConfigs.AddRange(vehicles);

            context.SaveChanges();
        }
    }
}
