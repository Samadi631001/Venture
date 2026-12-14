using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspect;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspect;
public interface IEnvironmentalAspectCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalAspectDto command);
    Task<Result<bool>> Edit(EditEnvironmentalAspectDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
