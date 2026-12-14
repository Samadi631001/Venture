using Epc.Company.Query;
using RiskManagement.Application.Contracts.FlwProcessBox;
namespace RiskManagement.Presentation.Facade.Contracts.FlwProcessBox;
public interface IFlwProcessBoxCommandFacade
{
    Task<Result<Guid>> Create(CreateFlwProcessBoxDto command);
    Task<Result<bool>> Edit(EditFlwProcessBoxDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
