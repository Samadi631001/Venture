using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessmentDetail;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvironmentalAssessmentDetailCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvironmentalAssessmentDetailCommandFacade
{
    [RequirePermission(Permissions.EnvironmentalAssessmentDetailWrite)]
    public Task<Result<Guid>> Create(CreateEnvironmentalAssessmentDetailDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvironmentalAssessmentDetailDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailWrite)]
    public Task<Result<bool>> Edit(EditEnvironmentalAssessmentDetailDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvironmentalAssessmentDetailDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvironmentalAssessmentDetailDto, Result<bool>>(new DeleteEnvironmentalAssessmentDetailDto { Guid = guid, Revision = revision });

}
