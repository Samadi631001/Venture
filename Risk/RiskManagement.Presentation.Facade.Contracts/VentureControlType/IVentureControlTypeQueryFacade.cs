using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlType;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControlType;
public interface IVentureControlTypeQueryFacade
{
    Task<Result<List<VentureControlTypeListDto>>> List();
    Task<Result<VentureControlTypeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureControlTypeComboDto>>> GetForCombo();
}
