using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Approach;
namespace RiskManagement.Presentation.Facade.Contracts.Approach;
public interface IApproachQueryFacade
{
    Task<Result<List<ApproachListDto>>> List();
    Task<Result<ApproachDetailDto>> GetDetails(Guid guid);
    Task<Result<List<ApproachComboDto>>> GetForCombo();
}
