using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskIdentification;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskIdentification;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskIdentificationCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskIdentificationCommandFacade
{
    [RequirePermission(Permissions.RiskIdentificationWrite)]
    public Task<Result<Guid>> Create(CreateRiskIdentificationDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskIdentificationDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskIdentificationWrite)]
    public Task<Result<bool>> Edit(EditRiskIdentificationDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskIdentificationDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskIdentificationDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskIdentificationDto, Result<bool>>(new DeleteRiskIdentificationDto { Guid = guid, Revision = revision });

}
