using System;

namespace congestion.calculator.Core.Domain.Services
{
    public interface ITollSchedule
    {
        int GetFee(DateTime dateTime, int cityId);
    }
}
