using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComControl;
namespace RiskManagement.Presentation.Facade.Contracts.IdentityComControl;
public interface IIdentityComControlQueryFacade
{
    Task<Result<List<IdentityComControlListDto>>> List();
    Task<Result<IdentityComControlDetailDto>> GetDetails(Guid guid);
    Task<Result<List<IdentityComControlComboDto>>> GetForCombo();
}
