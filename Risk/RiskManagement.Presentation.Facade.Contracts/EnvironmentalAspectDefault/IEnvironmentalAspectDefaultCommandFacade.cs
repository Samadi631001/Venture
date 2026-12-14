using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspectDefault;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspectDefault;
public interface IEnvironmentalAspectDefaultCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalAspectDefaultDto command);
    Task<Result<bool>> Edit(EditEnvironmentalAspectDefaultDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
