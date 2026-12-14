using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponse;
namespace RiskManagement.Presentation.Facade.Contracts.VentureResponse;
public interface IVentureResponseQueryFacade
{
    Task<Result<List<VentureResponseListDto>>> List();
    Task<Result<VentureResponseDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VentureResponseComboDto>>> GetForCombo();
}
