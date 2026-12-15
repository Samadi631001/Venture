using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspect;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspect;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class EnvironmentalAspectQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalAspectQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalAspectRead)]
    public async Task<Result<List<EnvironmentalAspectListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalAspectListDto>>>();

    [RequirePermission(Permissions.EnvironmentalAspectRead)]
    public async Task<Result<EnvironmentalAspectDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalAspectDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalAspectRead)]
    public async Task<Result<List<EnvironmentalAspectComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalAspectComboDto>>>();
}
