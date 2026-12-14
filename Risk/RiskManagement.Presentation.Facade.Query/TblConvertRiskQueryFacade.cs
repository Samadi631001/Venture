using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.TblConvertRisk;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.TblConvertRisk;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class TblConvertRiskQueryFacade(IQueryBusAsync queryBusAsync) : ITblConvertRiskQueryFacade
{
    [RequirePermission(Permissions.TblConvertRiskRead)]
    public Task<Result<List<TblConvertRiskListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<TblConvertRiskListDto>>>();

    [RequirePermission(Permissions.TblConvertRiskRead)]
    public Task<Result<TblConvertRiskDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<TblConvertRiskDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.TblConvertRiskRead)]
    public Task<Result<List<TblConvertRiskComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<TblConvertRiskComboDto>>>();

}
