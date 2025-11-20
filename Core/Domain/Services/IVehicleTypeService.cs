using congestion.calculator.Core.Domain.Models;

namespace congestion.calculator.Core.Domain.Services
{
    public interface IVehicleTypeService
    {
        bool IsTollFree(IVehicle vehicle, int cityId);
    }
}
