using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibleUnit;
namespace RiskManagement.Presentation.Facade.Contracts.VentureResponsibleUnit;
public interface IVentureResponsibleUnitCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureResponsibleUnitDto command);
    Task<Result<bool>> Edit(EditVentureResponsibleUnitDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
