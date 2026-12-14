using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvironmentalTemplateAspectQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalTemplateAspectQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    public Task<Result<List<EnvironmentalTemplateAspectListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateAspectListDto>>>();

    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    public Task<Result<EnvironmentalTemplateAspectDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvironmentalTemplateAspectDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    public Task<Result<List<EnvironmentalTemplateAspectComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalTemplateAspectComboDto>>>();

}
