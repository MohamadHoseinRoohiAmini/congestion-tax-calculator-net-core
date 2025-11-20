using System;

namespace congestion.calculator.Core.Core.Domain.Services
{
    public interface IHolidayService
    {
        bool IsTollFreeDate(DateTime date, int cityId);
    }
}
