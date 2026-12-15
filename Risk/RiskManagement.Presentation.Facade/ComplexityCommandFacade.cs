using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Complexity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Complexity;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class ComplexityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IComplexityCommandFacade
{
    [RequirePermission(Permissions.ComplexityWrite)]
    public async Task<Result<Guid>> Create(CreateComplexityDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateComplexityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ComplexityWrite)]
    public async Task<Result<bool>> Edit(EditComplexityDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditComplexityDto, Result<bool>>(command);

    [RequirePermission(Permissions.ComplexityDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteComplexityDto, Result<bool>>(new DeleteComplexityDto { Guid = guid, Revision = revision });
}
