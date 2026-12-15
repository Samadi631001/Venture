using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessment;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessment;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class EnvironmentalAssessmentQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalAssessmentQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
    public async Task<Result<List<EnvironmentalAssessmentListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalAssessmentListDto>>>();

    [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
    public async Task<Result<EnvironmentalAssessmentDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalAssessmentDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
    public async Task<Result<List<EnvironmentalAssessmentComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalAssessmentComboDto>>>();
}
