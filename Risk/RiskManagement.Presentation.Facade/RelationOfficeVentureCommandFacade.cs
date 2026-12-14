using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationOfficeVenture;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RelationOfficeVenture;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RelationOfficeVentureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRelationOfficeVentureCommandFacade
{
    [RequirePermission(Permissions.RelationOfficeVentureWrite)]
    public Task<Result<Guid>> Create(CreateRelationOfficeVentureDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRelationOfficeVentureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RelationOfficeVentureWrite)]
    public Task<Result<bool>> Edit(EditRelationOfficeVentureDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRelationOfficeVentureDto, Result<bool>>(command);

    [RequirePermission(Permissions.RelationOfficeVentureDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRelationOfficeVentureDto, Result<bool>>(new DeleteRelationOfficeVentureDto(guid, revision));

}
