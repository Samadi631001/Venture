using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControl;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControl;
public interface IVentureControlQueryFacade
{
    Task<Result<List<VentureControlListDto>>> List();
    Task<Result<VentureControlDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureControlComboDto>>> GetForCombo();
}
