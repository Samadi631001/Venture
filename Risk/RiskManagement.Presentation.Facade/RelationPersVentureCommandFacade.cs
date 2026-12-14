using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationPersVenture;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RelationPersVenture;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RelationPersVentureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRelationPersVentureCommandFacade
{
    [RequirePermission(Permissions.RelationPersVentureWrite)]
    public Task<Result<Guid>> Create(CreateRelationPersVentureDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRelationPersVentureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RelationPersVentureDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRelationPersVentureDto, Result<bool>>(new DeleteRelationPersVentureDto(guid, revision));

}
