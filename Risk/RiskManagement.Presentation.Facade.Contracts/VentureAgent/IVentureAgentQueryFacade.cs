using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureAgent;
namespace RiskManagement.Presentation.Facade.Contracts.VentureAgent;
public interface IVentureAgentQueryFacade
{
    Task<Result<List<VentureAgentListDto>>> List();
    Task<Result<VentureAgentDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureAgentComboDto>>> GetForCombo();
}
