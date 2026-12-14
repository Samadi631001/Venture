using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskGrade;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskGrade;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class RiskGradeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IRiskGradeCommandFacade
{
    [RequirePermission(Permissions.RiskGradeWrite)]
    public Task<Result<Guid>> Create(CreateRiskGradeDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateRiskGradeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskGradeWrite)]
    public Task<Result<bool>> Edit(EditRiskGradeDto command) =>
        responsiveCommandBusAsync.Dispatch<EditRiskGradeDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskGradeDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteRiskGradeDto, Result<bool>>(new DeleteRiskGradeDto { Guid = guid, Revision = revision });

}
