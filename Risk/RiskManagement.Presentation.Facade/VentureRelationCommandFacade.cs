using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureRelation;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureRelation;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureRelationCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureRelationCommandFacade
{
    [RequirePermission(Permissions.VentureRelationWrite)]
    public Task<Result<Guid>> Create(CreateVentureRelationDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureRelationDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureRelationWrite)]
    public Task<Result<bool>> Edit(EditVentureRelationDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureRelationDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureRelationDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureRelationDto, Result<bool>>(new DeleteVentureRelationDto { Guid = guid, Revision = revision });

}
