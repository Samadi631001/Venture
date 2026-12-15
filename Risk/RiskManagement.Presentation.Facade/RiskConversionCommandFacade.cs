using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskConversion;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskConversion;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class RiskConversionCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskConversionCommandFacade
{
    [RequirePermission(Permissions.RiskConversionWrite)]
    public async Task<Result<Guid>> Create(CreateRiskConversionDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskConversionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskConversionWrite)]
    public async Task<Result<bool>> Edit(EditRiskConversionDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskConversionDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskConversionDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskConversionDto, Result<bool>>(new DeleteRiskConversionDto { Guid = guid, Revision = revision });
}
