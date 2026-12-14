using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.FlwProcessBox;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.FlwProcessBox;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class FlwProcessBoxCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IFlwProcessBoxCommandFacade
{
    [RequirePermission(Permissions.FlwProcessBoxWrite)]
    public Task<Result<Guid>> Create(CreateFlwProcessBoxDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateFlwProcessBoxDto, Result<Guid>>(command);

    [RequirePermission(Permissions.FlwProcessBoxWrite)]
    public Task<Result<bool>> Edit(EditFlwProcessBoxDto command) =>
        responsiveCommandBusAsync.Dispatch<EditFlwProcessBoxDto, Result<bool>>(command);

    [RequirePermission(Permissions.FlwProcessBoxDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteFlwProcessBoxDto, Result<bool>>(new DeleteFlwProcessBoxDto(guid, revision));

}
