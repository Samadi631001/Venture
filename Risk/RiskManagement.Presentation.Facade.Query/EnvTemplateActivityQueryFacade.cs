using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateActivity;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvTemplateActivityQueryFacade(IQueryBusAsync queryBusAsync) : IEnvTemplateActivityQueryFacade
{
    [RequirePermission(Permissions.EnvTemplateActivityRead)]
    public Task<Result<List<EnvTemplateActivityListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvTemplateActivityListDto>>>();

    [RequirePermission(Permissions.EnvTemplateActivityRead)]
    public Task<Result<EnvTemplateActivityDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvTemplateActivityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvTemplateActivityRead)]
    public Task<Result<List<EnvTemplateActivityComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvTemplateActivityComboDto>>>();

}
