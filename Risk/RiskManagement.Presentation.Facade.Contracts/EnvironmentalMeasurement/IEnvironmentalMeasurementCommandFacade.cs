using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalMeasurement;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalMeasurement;
public interface IEnvironmentalMeasurementCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalMeasurementDto command);
    Task<Result<bool>> Edit(EditEnvironmentalMeasurementDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
