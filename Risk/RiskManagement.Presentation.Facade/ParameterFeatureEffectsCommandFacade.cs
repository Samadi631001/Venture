using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ParameterFeatureEffects;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ParameterFeatureEffects;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class ParameterFeatureEffectsCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IParameterFeatureEffectsCommandFacade
{
    [RequirePermission(Permissions.ParameterFeatureEffectsWrite)]
    public Task<Result<Guid>> Create(CreateParameterFeatureEffectsDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateParameterFeatureEffectsDto, Result<Guid>>(command);

    [RequirePermission(Permissions.ParameterFeatureEffectsWrite)]
    public Task<Result<bool>> Edit(EditParameterFeatureEffectsDto command) =>
        responsiveCommandBusAsync.Dispatch<EditParameterFeatureEffectsDto, Result<bool>>(command);

    [RequirePermission(Permissions.ParameterFeatureEffectsDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteParameterFeatureEffectsDto, Result<bool>>(new DeleteParameterFeatureEffectsDto(guid, revision));

}
