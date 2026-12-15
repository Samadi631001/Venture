using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskAssessmentForm;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskAssessmentFormQueryFacade(IQueryBusAsync queryBusAsync) : IRiskAssessmentFormQueryFacade
{
    [RequirePermission(Permissions.RiskAssessmentFormRead)]
    public async Task<Result<List<RiskAssessmentFormListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskAssessmentFormListDto>>>();

    [RequirePermission(Permissions.RiskAssessmentFormRead)]
    public async Task<Result<RiskAssessmentFormDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskAssessmentFormDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskAssessmentFormRead)]
    public async Task<Result<List<RiskAssessmentFormComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskAssessmentFormComboDto>>>();
}
