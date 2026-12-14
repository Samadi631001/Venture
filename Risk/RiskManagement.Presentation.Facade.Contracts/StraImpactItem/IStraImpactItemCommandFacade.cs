using Epc.Company.Query;
using RiskManagement.Application.Contracts.StraImpactItem;
namespace RiskManagement.Presentation.Facade.Contracts.StraImpactItem;
public interface IStraImpactItemCommandFacade
{
    Task<Result<Guid>> Create(CreateStraImpactItemDto command);
    Task<Result<bool>> Edit(EditStraImpactItemDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
