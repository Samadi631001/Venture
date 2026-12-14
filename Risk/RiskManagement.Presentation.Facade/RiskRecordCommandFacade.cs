using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskRecord;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskRecord;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskRecordCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskRecordCommandFacade
{
    [RequirePermission(Permissions.RiskRecordWrite)]
    public Task<Result<Guid>> Create(CreateRiskRecordDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskRecordDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskRecordWrite)]
    public Task<Result<bool>> Edit(EditRiskRecordDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskRecordDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskRecordDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskRecordDto, Result<bool>>(new DeleteRiskRecordDto { Guid = guid, Revision = revision });

}
