using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessDorehHdr;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ProcessDorehHdr;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ProcessDorehHdrCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IProcessDorehHdrCommandFacade
{
    [RequirePermission(Permissions.ProcessDorehHdrWrite)]
    public Task<Result<Guid>> Create(CreateProcessDorehHdrDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateProcessDorehHdrDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ProcessDorehHdrWrite)]
    public Task<Result<bool>> Edit(EditProcessDorehHdrDto command) =>
        responsiveCommandBusAsync.Dispatch<EditProcessDorehHdrDto, Result<bool>>(command);

    [RequirePermission(Permissions.ProcessDorehHdrDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteProcessDorehHdrDto, Result<bool>>(new DeleteProcessDorehHdrDto(guid, revision));

}
