using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.InternalRiskType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.InternalRiskType;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class InternalRiskTypeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IInternalRiskTypeCommandFacade
{
    [RequirePermission(Permissions.InternalRiskTypeWrite)]
    public async Task<Result<Guid>> Create(CreateInternalRiskTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateInternalRiskTypeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.InternalRiskTypeWrite)]
    public async Task<Result<bool>> Edit(EditInternalRiskTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditInternalRiskTypeDto, Result<bool>>(command);

    [RequirePermission(Permissions.InternalRiskTypeDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteInternalRiskTypeDto, Result<bool>>(new DeleteInternalRiskTypeDto { Guid = guid, Revision = revision });
}
