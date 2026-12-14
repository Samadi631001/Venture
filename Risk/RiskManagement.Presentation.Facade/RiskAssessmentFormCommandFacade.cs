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
    public Task<Result<Guid>> Create(CreateRiskAssessmentFormDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskAssessmentFormDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskAssessmentFormWrite)]
    public Task<Result<bool>> Edit(EditRiskAssessmentFormDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskAssessmentFormDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskAssessmentFormDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskAssessmentFormDto, Result<bool>>(new DeleteRiskAssessmentFormDto { Guid = guid, Revision = revision });

}
