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
    public async Task<Result<Guid>> Create(CreateVentureRelationDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureRelationDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureRelationWrite)]
    public async Task<Result<bool>> Edit(EditVentureRelationDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureRelationDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureRelationDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureRelationDto, Result<bool>>(new DeleteVentureRelationDto { Guid = guid, Revision = revision });
}
