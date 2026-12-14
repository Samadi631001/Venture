using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Durance;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Durance;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class DuranceCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IDuranceCommandFacade
{
    [RequirePermission(Permissions.DuranceWrite)]
    public Task<Result<Guid>> Create(CreateDuranceDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateDuranceDto, Result<Guid>>(command);

    [RequirePermission(Permissions.DuranceWrite)]
    public Task<Result<bool>> Edit(EditDuranceDto command) =>
        responsiveCommandBusAsync.Dispatch<EditDuranceDto, Result<bool>>(command);

    [RequirePermission(Permissions.DuranceDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteDuranceDto, Result<bool>>(new DeleteDuranceDto(guid, revision));

}
