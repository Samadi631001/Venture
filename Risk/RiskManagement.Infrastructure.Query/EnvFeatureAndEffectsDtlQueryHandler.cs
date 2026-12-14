using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsDtl;
using RiskManagement.Domain.EnvFeatureAndEffectsDtlAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvFeatureAndEffectsDtlQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvFeatureAndEffectsDtlListDto>>>,
      IQueryHandlerAsync<Result<EnvFeatureAndEffectsDtlDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvFeatureAndEffectsDtlComboDto>>>
{
    private IQueryable<EnvFeatureAndEffectsDtl> Items => context.EnvFeatureAndEffectsDtlRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvFeatureAndEffectsDtlListDto>>> Handle() =>
        Result<List<EnvFeatureAndEffectsDtlListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureAndEffectsDtlListDto(x.Id, x.Guid, x.Revision, x.EnvFeatureAndEffectsHdrFkey, x.EnvActivityFkey, x.SFiziki, x.PhsicalId, x.SEnteshar, x.DischargeId, x.SSami, x.TaxicId, x.SControl, x.ControlId, x.SDegree, x.DegreeId, x.SHasasiat, x.SensitivityId, x.SArzyabi, x.LifeCycleId, x.SElzamat, x.LegalreqId, x.STahlil, x.WastOfReqId, x.QQty, x.PEhtemalVo, x.ProbabiliddadId, x.DAshkar, x.DetectabilityId, x.CFZaribControl, x.CoefficientId, x.Actions, x.IsNormal, x.IsnotNormal, x.IsEmergency, x.DangerType)).ToListAsync());

    public async Task<Result<EnvFeatureAndEffectsDtlDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvFeatureAndEffectsDtlDetailDto(x.Id, x.Guid, x.Revision, x.EnvFeatureAndEffectsHdrFkey, x.EnvActivityFkey, x.SFiziki, x.PhsicalId, x.SEnteshar, x.DischargeId, x.SSami, x.TaxicId, x.SControl, x.ControlId, x.SDegree, x.DegreeId, x.SHasasiat, x.SensitivityId, x.SArzyabi, x.LifeCycleId, x.SElzamat, x.LegalreqId, x.STahlil, x.WastOfReqId, x.QQty, x.PEhtemalVo, x.ProbabiliddadId, x.DAshkar, x.DetectabilityId, x.CFZaribControl, x.CoefficientId, x.Actions, x.IsNormal, x.IsnotNormal, x.IsEmergency, x.DangerType)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvFeatureAndEffectsDtlDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvFeatureAndEffectsDtlDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvFeatureAndEffectsDtlComboDto>>> IQueryHandlerAsync<Result<List<EnvFeatureAndEffectsDtlComboDto>>>.Handle() =>
        Result<List<EnvFeatureAndEffectsDtlComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureAndEffectsDtlComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
