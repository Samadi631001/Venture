using Epc.Company.Query;
using RiskManagement.Application.Contracts.Consequence;
namespace RiskManagement.Presentation.Facade.Contracts.Consequence;
public interface IConsequenceCommandFacade
{
    Task<Result<Guid>> Create(CreateConsequenceDto command);
    Task<Result<bool>> Edit(EditConsequenceDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
