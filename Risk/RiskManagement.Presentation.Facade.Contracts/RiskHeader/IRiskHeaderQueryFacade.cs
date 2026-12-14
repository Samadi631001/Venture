using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskHeader;
namespace RiskManagement.Presentation.Facade.Contracts.RiskHeader;
public interface IRiskHeaderQueryFacade
{
    Task<Result<List<RiskHeaderListDto>>> List();
    Task<Result<RiskHeaderDetailDto>> GetDetails(Guid guid);
    Task<Result<List<RiskHeaderComboDto>>> GetForCombo();
}
