using congestion.calculator.Core.Core.Domain.Services;
using congestion.calculator.Infrastructure.Presistence;
using System;
using System.Linq;

namespace congestion.calculator.Infrastructure.Services
{
    public class HolidayServiceFromDb : IHolidayService
    {
        private readonly TaxDbContext _context;

        public HolidayServiceFromDb(TaxDbContext context)
        {
            _context = context;
        }

        public bool IsTollFreeDate(DateTime date, int cityId)
        {
            var city = _context.Cities.First(c => c.Id == cityId);
            var dateOnly = date.Date;

            if (city.IsWeekendTollFree &&
                (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday))
                return true;

            if (city.IsJulyTollFree && date.Month == 7)
                return true;

            var isFree = _context.TollFreeDates
                .Any(d => d.CityConfigId == cityId && d.Date == dateOnly);

            return isFree;
        }
    }
}
