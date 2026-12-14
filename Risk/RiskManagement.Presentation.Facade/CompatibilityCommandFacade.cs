using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Compatibility;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Compatibility;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class CompatibilityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : ICompatibilityCommandFacade
{
    [RequirePermission(Permissions.CompatibilityWrite)]
    public Task<Result<Guid>> Create(CreateCompatibilityDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateCompatibilityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.CompatibilityWrite)]
    public Task<Result<bool>> Edit(EditCompatibilityDto command) =>
        responsiveCommandBusAsync.Dispatch<EditCompatibilityDto, Result<bool>>(command);

    [RequirePermission(Permissions.CompatibilityDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteCompatibilityDto, Result<bool>>(new DeleteCompatibilityDto { Guid = guid, Revision = revision });

}
