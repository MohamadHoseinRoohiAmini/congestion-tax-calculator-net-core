using congestion.calculator.Core.Core.Domain.Entities;

namespace congestion.calculator.Core.Core.Domain.Services
{
    public interface ICityTaxConfigProvider
    {
        CityConfig GetCityByName(string cityName);
    }
}
