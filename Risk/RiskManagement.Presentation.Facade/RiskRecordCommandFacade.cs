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
    public async Task<Result<Guid>> Create(CreateRiskRecordDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskRecordDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskRecordWrite)]
    public async Task<Result<bool>> Edit(EditRiskRecordDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskRecordDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskRecordDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskRecordDto, Result<bool>>(new DeleteRiskRecordDto { Guid = guid, Revision = revision });
}
