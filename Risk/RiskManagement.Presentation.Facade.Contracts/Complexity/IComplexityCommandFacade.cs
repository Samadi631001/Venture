using Epc.Company.Query;
using RiskManagement.Application.Contracts.Complexity;
namespace RiskManagement.Presentation.Facade.Contracts.Complexity;
public interface IComplexityCommandFacade
{
    Task<Result<Guid>> Create(CreateComplexityDto command);
    Task<Result<bool>> Edit(EditComplexityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
