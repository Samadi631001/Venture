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
    public Task<Result<Guid>> Create(CreateVentureAnalysisDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureAnalysisDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureAnalysisWrite)]
    public Task<Result<bool>> Edit(EditVentureAnalysisDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureAnalysisDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureAnalysisDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureAnalysisDto, Result<bool>>(new DeleteVentureAnalysisDto { Guid = guid, Revision = revision });

}
