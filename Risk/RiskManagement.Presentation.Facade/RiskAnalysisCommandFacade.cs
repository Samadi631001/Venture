using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysis;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class RiskAnalysisCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskAnalysisCommandFacade
{
    [RequirePermission(Permissions.RiskAnalysisWrite)]
    public async Task<Result<Guid>> Create(CreateRiskAnalysisDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskAnalysisDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskAnalysisWrite)]
    public async Task<Result<bool>> Edit(EditRiskAnalysisDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskAnalysisDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskAnalysisDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskAnalysisDto, Result<bool>>(new DeleteRiskAnalysisDto { Guid = guid, Revision = revision });
}
