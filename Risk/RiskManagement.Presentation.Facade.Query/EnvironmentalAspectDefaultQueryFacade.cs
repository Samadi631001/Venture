using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspectDefault;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvironmentalAspectDefaultQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalAspectDefaultQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
    public Task<Result<List<EnvironmentalAspectDefaultListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalAspectDefaultListDto>>>();

    [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
    public Task<Result<EnvironmentalAspectDefaultDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvironmentalAspectDefaultDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
    public Task<Result<List<EnvironmentalAspectDefaultComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvironmentalAspectDefaultComboDto>>>();

}
