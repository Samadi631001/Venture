using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.HdrStructure;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.HdrStructure;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class HdrStructureQueryFacade(IQueryBusAsync queryBusAsync) : IHdrStructureQueryFacade
{
    [RequirePermission(Permissions.HdrStructureRead)]
    public Task<Result<List<HdrStructureListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<HdrStructureListDto>>>();

    [RequirePermission(Permissions.HdrStructureRead)]
    public Task<Result<HdrStructureDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<HdrStructureDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.HdrStructureRead)]
    public Task<Result<List<HdrStructureComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<HdrStructureComboDto>>>();

}
