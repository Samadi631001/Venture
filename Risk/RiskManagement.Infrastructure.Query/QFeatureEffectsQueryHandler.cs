using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.QFeatureEffects;
using RiskManagement.Domain.QFeatureEffectsAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class QFeatureEffectsQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<QFeatureEffectsListDto>>>,
      IQueryHandlerAsync<Result<QFeatureEffectsDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<QFeatureEffectsComboDto>>>
{
    private IQueryable<QFeatureEffects> Items => context.QFeatureEffectsRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<QFeatureEffectsListDto>>> Handle() =>
        Result<List<QFeatureEffectsListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new QFeatureEffectsListDto(x.Id, x.Guid, x.Revision, x.ParameterFeatureEffectsId, x.ParameterQtyFeatureEffectsId, x.EnvFeatureAndEffectsDtlId, x.Amount, x.ParameterFeatureEffectsGuid)).ToListAsync());

    public async Task<Result<QFeatureEffectsDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new QFeatureEffectsDetailDto(x.Id, x.Guid, x.Revision, x.ParameterFeatureEffectsId, x.ParameterQtyFeatureEffectsId, x.EnvFeatureAndEffectsDtlId, x.Amount, x.ParameterFeatureEffectsGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<QFeatureEffectsDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<QFeatureEffectsDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<QFeatureEffectsComboDto>>> IQueryHandlerAsync<Result<List<QFeatureEffectsComboDto>>>.Handle() =>
        Result<List<QFeatureEffectsComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new QFeatureEffectsComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
