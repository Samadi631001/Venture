using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DtlStructure;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.DtlStructure;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class DtlStructureQueryFacade(IQueryBusAsync queryBusAsync) : IDtlStructureQueryFacade
{
    [RequirePermission(Permissions.DtlStructureRead)]
    public Task<Result<List<DtlStructureListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<DtlStructureListDto>>>();

    [RequirePermission(Permissions.DtlStructureRead)]
    public Task<Result<DtlStructureDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<DtlStructureDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.DtlStructureRead)]
    public Task<Result<List<DtlStructureComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<DtlStructureComboDto>>>();

}
