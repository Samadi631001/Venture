using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAnalysis;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureAnalysis;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureAnalysisCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureAnalysisCommandFacade
{
    [RequirePermission(Permissions.VentureAnalysisWrite)]
    public async Task<Result<Guid>> Create(CreateVentureAnalysisDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureAnalysisDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureAnalysisWrite)]
    public async Task<Result<bool>> Edit(EditVentureAnalysisDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureAnalysisDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureAnalysisDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureAnalysisDto, Result<bool>>(new DeleteVentureAnalysisDto { Guid = guid, Revision = revision });
}
