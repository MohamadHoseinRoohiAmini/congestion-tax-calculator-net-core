using congestion.calculator.Core.Core.Domain.Services;
using congestion.calculator.Infrastructure.Presistence;
using System;
using System.Linq;

namespace congestion.calculator.Infrastructure.Services
{
    public class TollScheduleFromDb : ITollSchedule
    {
        private readonly TaxDbContext _context;

        public TollScheduleFromDb(TaxDbContext context)
        {
            _context = context;
        }

        public int GetFee(DateTime dateTime, int cityId)
        {
            var time = dateTime.TimeOfDay;

            var interval = _context.TollIntervals
                .FirstOrDefault(t => t.CityConfigId == cityId
                                     && time >= t.Start
                                     && time <= t.End);

            return interval?.Amount ?? 0;
        }
    }
}
