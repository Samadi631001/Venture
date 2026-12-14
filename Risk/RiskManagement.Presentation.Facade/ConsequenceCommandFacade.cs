using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Consequence;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Consequence;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ConsequenceCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IConsequenceCommandFacade
{
    [RequirePermission(Permissions.ConsequenceWrite)]
    public Task<Result<Guid>> Create(CreateConsequenceDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateConsequenceDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ConsequenceWrite)]
    public Task<Result<bool>> Edit(EditConsequenceDto command) =>
        responsiveCommandBusAsync.Dispatch<EditConsequenceDto, Result<bool>>(command);

    [RequirePermission(Permissions.ConsequenceDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteConsequenceDto, Result<bool>>(new DeleteConsequenceDto { Guid = guid, Revision = revision });

}
