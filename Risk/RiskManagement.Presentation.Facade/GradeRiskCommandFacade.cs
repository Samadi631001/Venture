using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.GradeRisk;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.GradeRisk;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class GradeRiskCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IGradeRiskCommandFacade
{
    [RequirePermission(Permissions.GradeRiskWrite)]
    public Task<Result<Guid>> Create(CreateGradeRiskDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateGradeRiskDto, Result<Guid>>(command);

    [RequirePermission(Permissions.GradeRiskWrite)]
    public Task<Result<bool>> Edit(EditGradeRiskDto command) =>
        responsiveCommandBusAsync.Dispatch<EditGradeRiskDto, Result<bool>>(command);

    [RequirePermission(Permissions.GradeRiskDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteGradeRiskDto, Result<bool>>(new DeleteGradeRiskDto(guid, revision));

}
