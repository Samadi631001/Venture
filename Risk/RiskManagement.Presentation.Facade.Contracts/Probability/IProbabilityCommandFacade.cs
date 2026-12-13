using Epc.Company.Query;
using RiskManagement.Application.Contracts.Probability;
namespace RiskManagement.Presentation.Facade.Contracts.Probability;
public interface IProbabilityCommandFacade
{
    Task<Result<Guid>> Create(CreateProbabilityDto command);
    Task<Result<bool>> Edit(EditProbabilityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
