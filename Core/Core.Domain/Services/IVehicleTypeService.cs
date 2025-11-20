using congestion.calculator.Core.Core.Domain.Models;

namespace congestion.calculator.Core.Core.Domain.Services
{
    public interface IVehicleTypeService
    {
        bool IsTollFree(IVehicle vehicle, int cityId);
    }
}
