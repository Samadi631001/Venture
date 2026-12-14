using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateOffice;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateOffice;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvTemplateOfficeQueryFacade(IQueryBusAsync queryBusAsync) : IEnvTemplateOfficeQueryFacade
{
    [RequirePermission(Permissions.EnvTemplateOfficeRead)]
    public Task<Result<List<EnvTemplateOfficeListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvTemplateOfficeListDto>>>();

    [RequirePermission(Permissions.EnvTemplateOfficeRead)]
    public Task<Result<EnvTemplateOfficeDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvTemplateOfficeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvTemplateOfficeRead)]
    public Task<Result<List<EnvTemplateOfficeComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvTemplateOfficeComboDto>>>();

}
