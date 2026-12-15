using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureRelation;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureRelation;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureRelationQueryFacade(IQueryBusAsync queryBusAsync) : IVentureRelationQueryFacade
{
    [RequirePermission(Permissions.VentureRelationRead)]
    public async Task<Result<List<VentureRelationListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureRelationListDto>>>();

    [RequirePermission(Permissions.VentureRelationRead)]
    public async Task<Result<VentureRelationDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureRelationDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureRelationRead)]
    public async Task<Result<List<VentureRelationComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureRelationComboDto>>>();
}
