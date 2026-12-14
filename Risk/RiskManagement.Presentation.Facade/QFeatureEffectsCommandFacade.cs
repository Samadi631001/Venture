using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.QFeatureEffects;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.QFeatureEffects;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class QFeatureEffectsCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IQFeatureEffectsCommandFacade
{
    [RequirePermission(Permissions.QFeatureEffectsWrite)]
    public Task<Result<Guid>> Create(CreateQFeatureEffectsDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateQFeatureEffectsDto, Result<Guid>>(command);

    [RequirePermission(Permissions.QFeatureEffectsWrite)]
    public Task<Result<bool>> Edit(EditQFeatureEffectsDto command) =>
        responsiveCommandBusAsync.Dispatch<EditQFeatureEffectsDto, Result<bool>>(command);

    [RequirePermission(Permissions.QFeatureEffectsDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteQFeatureEffectsDto, Result<bool>>(new DeleteQFeatureEffectsDto(guid, revision));

}
