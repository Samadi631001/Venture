using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.DtlStructure;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.DtlStructure;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class DtlStructureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IDtlStructureCommandFacade
{
    [RequirePermission(Permissions.DtlStructureWrite)]
    public Task<Result<Guid>> Create(CreateDtlStructureDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateDtlStructureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.DtlStructureWrite)]
    public Task<Result<bool>> Edit(EditDtlStructureDto command) =>
        responsiveCommandBusAsync.Dispatch<EditDtlStructureDto, Result<bool>>(command);

    [RequirePermission(Permissions.DtlStructureDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteDtlStructureDto, Result<bool>>(new DeleteDtlStructureDto(guid, revision));

}
