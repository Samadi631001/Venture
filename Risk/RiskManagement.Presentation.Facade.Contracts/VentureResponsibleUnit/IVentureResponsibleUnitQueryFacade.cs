using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibleUnit;
namespace RiskManagement.Presentation.Facade.Contracts.VentureResponsibleUnit;
public interface IVentureResponsibleUnitQueryFacade
{
    Task<Result<List<VentureResponsibleUnitListDto>>> List();
    Task<Result<VentureResponsibleUnitDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureResponsibleUnitComboDto>>> GetForCombo();
}
