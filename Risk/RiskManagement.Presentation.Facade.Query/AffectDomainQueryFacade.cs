using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.AffectDomain;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.AffectDomain;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class AffectDomainQueryFacade(IQueryBusAsync queryBusAsync) : IAffectDomainQueryFacade
{
    [RequirePermission(Permissions.AffectDomainRead)]
    public Task<Result<List<AffectDomainListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<AffectDomainListDto>>>();

    [RequirePermission(Permissions.AffectDomainRead)]
    public Task<Result<AffectDomainDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<AffectDomainDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.AffectDomainRead)]
    public Task<Result<List<AffectDomainComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<AffectDomainComboDto>>>();

}
