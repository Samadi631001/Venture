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
    public async Task<Result<Guid>> Create(CreateEnvironmentalAssessmentDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateEnvironmentalAssessmentDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentWrite)]
    public async Task<Result<bool>> Edit(EditEnvironmentalAssessmentDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditEnvironmentalAssessmentDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalAssessmentDto, Result<bool>>(new DeleteEnvironmentalAssessmentDto { Guid = guid, Revision = revision });
}
