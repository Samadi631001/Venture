using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibility;
namespace RiskManagement.Presentation.Facade.Contracts.VentureResponsibility;
public interface IVentureResponsibilityCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureResponsibilityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
