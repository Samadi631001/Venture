using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportLayout;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ImportLayout;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ImportLayoutCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IImportLayoutCommandFacade
{
    [RequirePermission(Permissions.ImportLayoutWrite)]
    public async Task<Result<Guid>> Create(CreateImportLayoutDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateImportLayoutDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ImportLayoutWrite)]
    public async Task<Result<bool>> Edit(EditImportLayoutDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditImportLayoutDto, Result<bool>>(command);

    [RequirePermission(Permissions.ImportLayoutDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteImportLayoutDto, Result<bool>>(new DeleteImportLayoutDto { Guid = guid, Revision = revision });
}
