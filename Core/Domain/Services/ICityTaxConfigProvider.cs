using congestion.calculator.Core.Domain.Entities;

namespace congestion.calculator.Core.Domain.Services
{
    public interface ICityTaxConfigProvider
    {
        CityConfig GetCityByName(string cityName);
    }
}
