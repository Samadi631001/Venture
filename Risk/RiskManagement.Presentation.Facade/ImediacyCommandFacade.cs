using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Imediacy;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Imediacy;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ImediacyCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IImediacyCommandFacade
{
    [RequirePermission(Permissions.ImediacyWrite)]
    public Task<Result<Guid>> Create(CreateImediacyDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateImediacyDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ImediacyWrite)]
    public Task<Result<bool>> Edit(EditImediacyDto command) =>
        responsiveCommandBusAsync.Dispatch<EditImediacyDto, Result<bool>>(command);

    [RequirePermission(Permissions.ImediacyDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteImediacyDto, Result<bool>>(new DeleteImediacyDto(guid, revision));

}
