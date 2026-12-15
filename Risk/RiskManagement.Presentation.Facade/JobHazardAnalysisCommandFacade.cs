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
    public async Task<Result<Guid>> Create(CreateJobHazardAnalysisDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateJobHazardAnalysisDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardAnalysisWrite)]
    public async Task<Result<bool>> Edit(EditJobHazardAnalysisDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditJobHazardAnalysisDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardAnalysisDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteJobHazardAnalysisDto, Result<bool>>(new DeleteJobHazardAnalysisDto { Guid = guid, Revision = revision });
}
