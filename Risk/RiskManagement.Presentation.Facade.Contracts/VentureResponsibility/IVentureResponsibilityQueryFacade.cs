using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibility;
namespace RiskManagement.Presentation.Facade.Contracts.VentureResponsibility;
public interface IVentureResponsibilityQueryFacade
{
    Task<Result<List<VentureResponsibilityListDto>>> List();
    Task<Result<VentureResponsibilityDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureResponsibilityComboDto>>> GetForCombo();
}
