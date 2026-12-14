using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlStatus;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
public interface IVentureControlStatusQueryFacade
{
    Task<Result<List<VentureControlStatusListDto>>> List();
    Task<Result<VentureControlStatusDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureControlStatusComboDto>>> GetForCombo();
}
