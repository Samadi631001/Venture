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
    public async Task<Result<Guid>> Create(CreateRiskGradeDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateRiskGradeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.RiskGradeWrite)]
    public async Task<Result<bool>> Edit(EditRiskGradeDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditRiskGradeDto, Result<bool>>(command);

    [RequirePermission(Permissions.RiskGradeDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteRiskGradeDto, Result<bool>>(new DeleteRiskGradeDto { Guid = guid, Revision = revision });
}
