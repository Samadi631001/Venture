using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliState;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControliState;
public interface IVentureControliStateQueryFacade
{
    Task<Result<List<VentureControliStateListDto>>> List();
    Task<Result<VentureControliStateDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureControliStateComboDto>>> GetForCombo();
}
