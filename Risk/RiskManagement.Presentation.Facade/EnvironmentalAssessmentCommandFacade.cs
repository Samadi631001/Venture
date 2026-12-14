using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessment;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessment;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvironmentalAssessmentCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalAssessmentCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalAssessmentWrite)]
    public Task<Result<Guid>> Create(CreateEnvironmentalAssessmentDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalAssessmentDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalAssessmentDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalAssessmentDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalAssessmentDto, Result<bool>>(new DeleteEnvironmentalAssessmentDto { Guid = guid, Revision = revision });

}
