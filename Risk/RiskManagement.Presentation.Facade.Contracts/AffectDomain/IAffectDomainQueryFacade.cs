using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.AffectDomain;
namespace RiskManagement.Presentation.Facade.Contracts.AffectDomain;
public interface IAffectDomainQueryFacade
{
    Task<Result<List<AffectDomainListDto>>> List();
    Task<Result<AffectDomainDetailDto>> GetDetails(Guid guid);
    Task<Result<List<AffectDomainComboDto>>> GetForCombo();
}
