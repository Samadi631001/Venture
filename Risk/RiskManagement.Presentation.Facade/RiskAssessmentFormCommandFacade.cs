using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAssessmentForm;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskAssessmentForm;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class RiskAssessmentFormCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskAssessmentFormCommandFacade
{
    [RequirePermission(Permissions.RiskAssessmentFormWrite)]
    public async Task<Result<Guid>> Create(CreateRiskAssessmentFormDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskAssessmentFormDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskAssessmentFormWrite)]
    public async Task<Result<bool>> Edit(EditRiskAssessmentFormDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskAssessmentFormDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskAssessmentFormDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskAssessmentFormDto, Result<bool>>(new DeleteRiskAssessmentFormDto { Guid = guid, Revision = revision });
}
