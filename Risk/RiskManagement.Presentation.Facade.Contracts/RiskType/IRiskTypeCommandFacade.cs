using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskType;
namespace RiskManagement.Presentation.Facade.Contracts.RiskType;
public interface IRiskTypeCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskTypeDto command);
    Task<Result<bool>> Edit(EditRiskTypeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
