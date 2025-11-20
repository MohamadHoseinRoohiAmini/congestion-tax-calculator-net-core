using System;

namespace congestion.calculator.Core.Core.Domain.Services
{
    public interface ITollSchedule
    {
        int GetFee(DateTime dateTime, int cityId);
    }
}
