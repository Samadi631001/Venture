using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Durance;
namespace RiskManagement.Presentation.Facade.Contracts.Durance;
public interface IDuranceQueryFacade
{
    Task<Result<List<DuranceListDto>>> List();
    Task<Result<DuranceDetailDto>> GetDetails(Guid guid);
    Task<Result<List<DuranceComboDto>>> GetForCombo();
}
