using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardAnalysis;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardAnalysisCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardAnalysisCommandFacade
{
    [RequirePermission(Permissions.JobHazardAnalysisWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardAnalysisDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardAnalysisDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardAnalysisWrite)]
    public Task<Result<bool>> Edit(EditJobHazardAnalysisDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardAnalysisDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardAnalysisDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardAnalysisDto, Result<bool>>(new DeleteJobHazardAnalysisDto { Guid = guid, Revision = revision });

}
