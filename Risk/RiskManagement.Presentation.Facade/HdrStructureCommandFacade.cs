using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.HdrStructure;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.HdrStructure;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class HdrStructureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IHdrStructureCommandFacade
{
    [RequirePermission(Permissions.HdrStructureWrite)]
    public Task<Result<Guid>> Create(CreateHdrStructureDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateHdrStructureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.HdrStructureWrite)]
    public Task<Result<bool>> Edit(EditHdrStructureDto command) =>
        responsiveCommandBusAsync.Dispatch<EditHdrStructureDto, Result<bool>>(command);

    [RequirePermission(Permissions.HdrStructureDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteHdrStructureDto, Result<bool>>(new DeleteHdrStructureDto(guid, revision));

}
