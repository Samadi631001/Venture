using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessmentDetail;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class EnvironmentalAssessmentDetailQueryFacade(IQueryBusAsync queryBusAsync) : IEnvironmentalAssessmentDetailQueryFacade
{
    [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
    public async Task<Result<List<EnvironmentalAssessmentDetailListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalAssessmentDetailListDto>>>();

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
    public async Task<Result<EnvironmentalAssessmentDetailDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<EnvironmentalAssessmentDetailDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
    public async Task<Result<List<EnvironmentalAssessmentDetailComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<EnvironmentalAssessmentDetailComboDto>>>();
}
