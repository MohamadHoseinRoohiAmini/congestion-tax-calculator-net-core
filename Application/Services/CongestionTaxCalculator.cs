using congestion.calculator.Core.Core.Domain.Models;
using congestion.calculator.Core.Core.Domain.Services;
using System;
using System.Linq;
public class CongestionTaxCalculator
{
    private readonly ITollSchedule _tollSchedule;
    private readonly IHolidayService _holidayService;
    private readonly IVehicleTypeService _vehicleTypeService;
    private readonly ICityTaxConfigProvider _cityProvider;

    public CongestionTaxCalculator(
        ITollSchedule tollSchedule,
        IHolidayService holidayService,
        IVehicleTypeService vehicleTypeService,
        ICityTaxConfigProvider cityProvider)
    {
        _tollSchedule = tollSchedule;
        _holidayService = holidayService;
        _vehicleTypeService = vehicleTypeService;
        _cityProvider = cityProvider;
    }

    public int GetTax(IVehicle vehicle, DateTime[] dates, string cityName = "Gothenburg")
    {
        if (dates == null || dates.Length == 0)
            return 0;

        var city = _cityProvider.GetCityByName(cityName);
        var cityId = city.Id;

        if (_vehicleTypeService.IsTollFree(vehicle, cityId))
            return 0;

        // Group by day (per-day cap)
        var groupedByDay = dates
            .OrderBy(d => d)
            .GroupBy(d => d.Date);

        int totalTax = 0;

        foreach (var dayGroup in groupedByDay)
        {
            var dayDates = dayGroup.OrderBy(d => d).ToList();

            int dayFee = CalculateDayFee(dayDates, cityId);
            dayFee = Math.Min(dayFee, city.DailyCap);   // per-day cap

            totalTax += dayFee;
        }

        return totalTax;
    }

    private int CalculateDayFee(System.Collections.Generic.List<DateTime> sortedDates, int cityId)
    {
        if (!sortedDates.Any())
            return 0;

        DateTime intervalStart = sortedDates[0];
        int totalFee = 0;
        int maxFee = GetSinglePassFee(intervalStart, cityId);

        for (int i = 1; i < sortedDates.Count; i++)
        {
            var current = sortedDates[i];
            var diff = current - intervalStart;

            int currentFee = GetSinglePassFee(current, cityId);

            if (diff.TotalMinutes <= 60)
            {
                if (currentFee > maxFee)
                    maxFee = currentFee;
            }
            else
            {
                totalFee += maxFee;
                intervalStart = current;
                maxFee = currentFee;
            }
        }

        totalFee += maxFee;
        return totalFee;
    }

    private int GetSinglePassFee(DateTime date, int cityId)
    {
        if (_holidayService.IsTollFreeDate(date, cityId))
            return 0;

        return _tollSchedule.GetFee(date, cityId);
    }
}