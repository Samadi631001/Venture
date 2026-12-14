using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsHdr;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsHdr;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvFeatureAndEffectsHdrCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvFeatureAndEffectsHdrCommandFacade
{
    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrWrite)]
    public Task<Result<Guid>> Create(CreateEnvFeatureAndEffectsHdrDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvFeatureAndEffectsHdrDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrWrite)]
    public Task<Result<bool>> Edit(EditEnvFeatureAndEffectsHdrDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvFeatureAndEffectsHdrDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvFeatureAndEffectsHdrDto, Result<bool>>(new DeleteEnvFeatureAndEffectsHdrDto(guid, revision));

}
