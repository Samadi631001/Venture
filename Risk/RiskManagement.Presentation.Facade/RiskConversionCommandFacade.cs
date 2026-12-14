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
    public Task<Result<Guid>> Create(CreateRiskConversionDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskConversionDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskConversionWrite)]
    public Task<Result<bool>> Edit(EditRiskConversionDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskConversionDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskConversionDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskConversionDto, Result<bool>>(new DeleteRiskConversionDto { Guid = guid, Revision = revision });

}
