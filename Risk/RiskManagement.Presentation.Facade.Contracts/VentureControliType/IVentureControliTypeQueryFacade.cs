using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliType;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControliType;
public interface IVentureControliTypeQueryFacade
{
    Task<Result<List<VentureControliTypeListDto>>> List();
    Task<Result<VentureControliTypeDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureControliTypeComboDto>>> GetForCombo();
}
