using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.GradeRisk;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.GradeRisk;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class GradeRiskQueryFacade(IQueryBusAsync queryBusAsync) : IGradeRiskQueryFacade
{
    [RequirePermission(Permissions.GradeRiskRead)]
    public Task<Result<List<GradeRiskListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<GradeRiskListDto>>>();

    [RequirePermission(Permissions.GradeRiskRead)]
    public Task<Result<GradeRiskDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<GradeRiskDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.GradeRiskRead)]
    public Task<Result<List<GradeRiskComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<GradeRiskComboDto>>>();

    [RequirePermission(Permissions.GradeRiskRead)]
    public Task<Result<List<GradeRiskMatrixDto>>> GetMatrix() =>
        queryBusAsync.Dispatch<Result<List<GradeRiskMatrixDto>>>();
}
