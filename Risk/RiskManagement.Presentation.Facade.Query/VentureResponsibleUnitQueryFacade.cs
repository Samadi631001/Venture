using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibleUnit;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibleUnit;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureResponsibleUnitQueryFacade(IQueryBusAsync queryBusAsync) : IVentureResponsibleUnitQueryFacade
{
    [RequirePermission(Permissions.VentureResponsibleUnitRead)]
    public Task<Result<List<VentureResponsibleUnitListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureResponsibleUnitListDto>>>();

    [RequirePermission(Permissions.VentureResponsibleUnitRead)]
    public Task<Result<VentureResponsibleUnitDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureResponsibleUnitDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureResponsibleUnitRead)]
    public Task<Result<List<VentureResponsibleUnitComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureResponsibleUnitComboDto>>>();

}
