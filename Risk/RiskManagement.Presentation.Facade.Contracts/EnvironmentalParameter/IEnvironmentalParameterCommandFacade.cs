using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalParameter;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalParameter;
public interface IEnvironmentalParameterCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalParameterDto command);
    Task<Result<bool>> Edit(EditEnvironmentalParameterDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
