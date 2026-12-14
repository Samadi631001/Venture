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
    public Task<Result<Guid>> Create(CreateInternalRiskTypeDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateInternalRiskTypeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.InternalRiskTypeWrite)]
    public Task<Result<bool>> Edit(EditInternalRiskTypeDto command) =>
        responsiveCommandBusAsync.Dispatch<EditInternalRiskTypeDto, Result<bool>>(command);

    [RequirePermission(Permissions.InternalRiskTypeDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteInternalRiskTypeDto, Result<bool>>(new DeleteInternalRiskTypeDto { Guid = guid, Revision = revision });

}
