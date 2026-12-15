using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportField;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ImportField;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ImportFieldCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IImportFieldCommandFacade
{
    [RequirePermission(Permissions.ImportFieldWrite)]
    public async Task<Result<Guid>> Create(CreateImportFieldDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateImportFieldDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ImportFieldWrite)]
    public async Task<Result<bool>> Edit(EditImportFieldDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditImportFieldDto, Result<bool>>(command);

    [RequirePermission(Permissions.ImportFieldDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteImportFieldDto, Result<bool>>(new DeleteImportFieldDto { Guid = guid, Revision = revision });
}
