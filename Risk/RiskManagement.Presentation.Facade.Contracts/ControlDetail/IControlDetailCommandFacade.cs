using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlDetail;
namespace RiskManagement.Presentation.Facade.Contracts.ControlDetail;
public interface IControlDetailCommandFacade
{
    Task<Result<Guid>> Create(CreateControlDetailDto command);
    Task<Result<bool>> Edit(EditControlDetailDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
