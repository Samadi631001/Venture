using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Probability;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Probability;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ProbabilityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IProbabilityCommandFacade
{
    [RequirePermission(Permissions.ProbabilityWrite)]
    public async Task<Result<Guid>> Create(CreateProbabilityDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateProbabilityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ProbabilityWrite)]
    public async Task<Result<bool>> Edit(EditProbabilityDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditProbabilityDto, Result<bool>>(command);

    [RequirePermission(Permissions.ProbabilityDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteProbabilityDto, Result<bool>>(new DeleteProbabilityDto { Guid = guid, Revision = revision });
}
