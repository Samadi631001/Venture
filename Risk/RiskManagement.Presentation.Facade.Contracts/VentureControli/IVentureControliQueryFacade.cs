using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControli;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControli;
public interface IVentureControliQueryFacade
{
    Task<Result<List<VentureControliListDto>>> List();
    Task<Result<VentureControliDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureControliComboDto>>> GetForCombo();
}
