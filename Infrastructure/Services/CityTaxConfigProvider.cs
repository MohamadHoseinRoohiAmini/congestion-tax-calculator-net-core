using congestion.calculator.Core.Core.Domain.Entities;
using congestion.calculator.Core.Core.Domain.Services;
using congestion.calculator.Infrastructure.Presistence;
using System;
using System.Linq;

namespace congestion.calculator.Infrastructure.Services
{
    public class CityTaxConfigProvider : ICityTaxConfigProvider
    {
        private readonly TaxDbContext _context;

        public CityTaxConfigProvider(TaxDbContext context)
        {
            _context = context;
        }

        public CityConfig GetCityByName(string cityName)
        {
            var city = _context.Cities.FirstOrDefault(c => c.Name == cityName);
            if (city == null)
                throw new InvalidOperationException($"City '{cityName}' not found in tax configuration.");
            return city;
        }
    }
}
