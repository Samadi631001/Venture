using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumn;
namespace RiskManagement.Presentation.Facade.Contracts.VentureColumn;
public interface IVentureColumnQueryFacade
{
    Task<Result<List<VentureColumnListDto>>> List();
    Task<Result<VentureColumnDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureColumnComboDto>>> GetForCombo();
}
