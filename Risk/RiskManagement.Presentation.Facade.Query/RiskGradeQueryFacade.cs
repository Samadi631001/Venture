using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskGrade;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskGrade;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskGradeQueryFacade(IQueryBusAsync queryBusAsync) : IRiskGradeQueryFacade
{
    [RequirePermission(Permissions.RiskGradeRead)]
    public async Task<Result<List<RiskGradeListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskGradeListDto>>>();

    [RequirePermission(Permissions.RiskGradeRead)]
    public async Task<Result<RiskGradeDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskGradeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskGradeRead)]
    public async Task<Result<List<RiskGradeComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskGradeComboDto>>>();

    [RequirePermission(Permissions.RiskGradeRead)]
    public async Task<Result<List<RiskGradeMatrixDto>>> GetMatrix() =>
        await queryBusAsync.Dispatch<Result<List<RiskGradeMatrixDto>>>();
}
