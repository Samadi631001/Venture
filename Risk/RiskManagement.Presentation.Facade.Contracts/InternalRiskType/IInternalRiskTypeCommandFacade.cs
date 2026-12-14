using Epc.Company.Query;
using RiskManagement.Application.Contracts.InternalRiskType;
namespace RiskManagement.Presentation.Facade.Contracts.InternalRiskType;
public interface IInternalRiskTypeCommandFacade
{
    Task<Result<Guid>> Create(CreateInternalRiskTypeDto command);
    Task<Result<bool>> Edit(EditInternalRiskTypeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
