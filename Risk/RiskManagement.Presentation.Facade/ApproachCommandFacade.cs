using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Approach;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Approach;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ApproachCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IApproachCommandFacade
{
    [RequirePermission(Permissions.ApproachWrite)]
    public Task<Result<Guid>> Create(CreateApproachDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateApproachDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ApproachWrite)]
    public Task<Result<bool>> Edit(EditApproachDto command) =>
        responsiveCommandBusAsync.Dispatch<EditApproachDto, Result<bool>>(command);

    [RequirePermission(Permissions.ApproachDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteApproachDto, Result<bool>>(new DeleteApproachDto { Guid = guid, Revision = revision });

}
