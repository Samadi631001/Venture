using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.TblConvertRisk;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.TblConvertRisk;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class TblConvertRiskCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : ITblConvertRiskCommandFacade
{
    [RequirePermission(Permissions.TblConvertRiskWrite)]
    public Task<Result<Guid>> Create(CreateTblConvertRiskDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateTblConvertRiskDto, Result<Guid>>(command);

    [RequirePermission(Permissions.TblConvertRiskWrite)]
    public Task<Result<bool>> Edit(EditTblConvertRiskDto command) =>
        responsiveCommandBusAsync.Dispatch<EditTblConvertRiskDto, Result<bool>>(command);

    [RequirePermission(Permissions.TblConvertRiskDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteTblConvertRiskDto, Result<bool>>(new DeleteTblConvertRiskDto(guid, revision));

}
