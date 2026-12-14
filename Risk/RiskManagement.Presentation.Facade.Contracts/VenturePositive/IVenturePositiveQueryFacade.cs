using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositive;
namespace RiskManagement.Presentation.Facade.Contracts.VenturePositive;
public interface IVenturePositiveQueryFacade
{
    Task<Result<List<VenturePositiveListDto>>> List();
    Task<Result<VenturePositiveDetailDto>> GetDetails(Guid guid);
    Task<Result<List<VenturePositiveComboDto>>> GetForCombo();
}
