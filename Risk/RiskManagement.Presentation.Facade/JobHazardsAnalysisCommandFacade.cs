using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsAnalysis;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardsAnalysisCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardsAnalysisCommandFacade
{
    [RequirePermission(Permissions.JobHazardsAnalysisWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardsAnalysisDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardsAnalysisDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardsAnalysisWrite)]
    public Task<Result<bool>> Edit(EditJobHazardsAnalysisDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardsAnalysisDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardsAnalysisDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardsAnalysisDto, Result<bool>>(new DeleteJobHazardsAnalysisDto(guid, revision));

}
