using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumnName;
namespace RiskManagement.Presentation.Facade.Contracts.VentureColumnName;
public interface IVentureColumnNameQueryFacade
{
    Task<Result<List<VentureColumnNameListDto>>> List();
    Task<Result<VentureColumnNameDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureColumnNameComboDto>>> GetForCombo();
}
