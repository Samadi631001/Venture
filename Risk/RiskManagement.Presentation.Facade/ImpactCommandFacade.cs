using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Impact;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Impact;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ImpactCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IImpactCommandFacade
{
    [RequirePermission(Permissions.ImpactWrite)]
    public Task<Result<Guid>> Create(CreateImpactDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateImpactDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ImpactWrite)]
    public Task<Result<bool>> Edit(EditImpactDto command) =>
        responsiveCommandBusAsync.Dispatch<EditImpactDto, Result<bool>>(command);

    [RequirePermission(Permissions.ImpactDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteImpactDto, Result<bool>>(new DeleteImpactDto { Guid = guid, Revision = revision });

}
