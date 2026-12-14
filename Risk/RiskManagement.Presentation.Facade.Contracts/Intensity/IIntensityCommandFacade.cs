using Epc.Company.Query;
using RiskManagement.Application.Contracts.Intensity;
namespace RiskManagement.Presentation.Facade.Contracts.Intensity;
public interface IIntensityCommandFacade
{
    Task<Result<Guid>> Create(CreateIntensityDto command);
    Task<Result<bool>> Edit(EditIntensityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
