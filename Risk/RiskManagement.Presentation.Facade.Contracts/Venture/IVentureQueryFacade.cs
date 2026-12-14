using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Venture;
namespace RiskManagement.Presentation.Facade.Contracts.Venture;
public interface IVentureQueryFacade
{
    Task<Result<List<VentureListDto>>> List();
    Task<Result<VentureDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureComboDto>>> GetForCombo();
}
