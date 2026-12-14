using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityHeader;
namespace RiskManagement.Presentation.Facade.Contracts.IdentityHeader;
public interface IIdentityHeaderQueryFacade
{
    Task<Result<List<IdentityHeaderListDto>>> List();
    Task<Result<IdentityHeaderDetailDto>> GetDetails(Guid guid);
    Task<Result<List<IdentityHeaderComboDto>>> GetForCombo();
}
