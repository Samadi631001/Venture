using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsDtl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsDtl;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class EnvFeatureAndEffectsDtlCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IEnvFeatureAndEffectsDtlCommandFacade
{
    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlWrite)]
    public Task<Result<Guid>> Create(CreateEnvFeatureAndEffectsDtlDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateEnvFeatureAndEffectsDtlDto, Result<Guid>>(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlWrite)]
    public Task<Result<bool>> Edit(EditEnvFeatureAndEffectsDtlDto command) =>
        responsiveCommandBusAsync.Dispatch<EditEnvFeatureAndEffectsDtlDto, Result<bool>>(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteEnvFeatureAndEffectsDtlDto, Result<bool>>(new DeleteEnvFeatureAndEffectsDtlDto(guid, revision));

}
