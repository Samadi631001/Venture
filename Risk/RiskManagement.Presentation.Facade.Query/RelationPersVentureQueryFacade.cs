using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RelationPersVenture;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RelationPersVenture;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RelationPersVentureQueryFacade(IQueryBusAsync queryBusAsync) : IRelationPersVentureQueryFacade
{
    [RequirePermission(Permissions.RelationPersVentureRead)]
    public Task<Result<List<RelationPersVentureListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RelationPersVentureListDto>>>();

    [RequirePermission(Permissions.RelationPersVentureRead)]
    public Task<Result<RelationPersVentureDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RelationPersVentureDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RelationPersVentureRead)]
    public Task<Result<List<RelationPersVentureComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RelationPersVentureComboDto>>>();

}
