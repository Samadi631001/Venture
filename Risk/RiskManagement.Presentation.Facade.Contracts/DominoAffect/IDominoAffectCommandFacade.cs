using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoAffect;
namespace RiskManagement.Presentation.Facade.Contracts.DominoAffect;
public interface IDominoAffectCommandFacade
{
    Task<Result<Guid>> Create(CreateDominoAffectDto command);
    Task<Result<bool>> Edit(EditDominoAffectDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
