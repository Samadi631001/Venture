using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RelationOfficeVenture;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RelationOfficeVenture;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RelationOfficeVentureQueryFacade(IQueryBusAsync queryBusAsync) : IRelationOfficeVentureQueryFacade
{
    [RequirePermission(Permissions.RelationOfficeVentureRead)]
    public Task<Result<List<RelationOfficeVentureListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RelationOfficeVentureListDto>>>();

    [RequirePermission(Permissions.RelationOfficeVentureRead)]
    public Task<Result<RelationOfficeVentureDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RelationOfficeVentureDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RelationOfficeVentureRead)]
    public Task<Result<List<RelationOfficeVentureComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RelationOfficeVentureComboDto>>>();

}
