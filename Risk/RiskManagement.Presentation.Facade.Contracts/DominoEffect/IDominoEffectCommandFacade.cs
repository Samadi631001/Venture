using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoEffect;
namespace RiskManagement.Presentation.Facade.Contracts.DominoEffect;
public interface IDominoEffectCommandFacade
{
    Task<Result<Guid>> Create(CreateDominoEffectDto command);
    Task<Result<bool>> Edit(EditDominoEffectDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
