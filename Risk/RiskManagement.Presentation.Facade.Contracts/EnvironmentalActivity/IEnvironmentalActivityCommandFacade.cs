using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalActivity;
public interface IEnvironmentalActivityCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalActivityDto command);
    Task<Result<bool>> Edit(EditEnvironmentalActivityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
