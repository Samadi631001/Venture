using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ParameterFeatureEffects;
using RiskManagement.Domain.ParameterFeatureEffectsAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ParameterFeatureEffectsQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ParameterFeatureEffectsListDto>>>,
      IQueryHandlerAsync<Result<ParameterFeatureEffectsDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ParameterFeatureEffectsComboDto>>>
{
    private IQueryable<ParameterFeatureEffects> Items => context.ParameterFeatureEffectsRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ParameterFeatureEffectsListDto>>> Handle() =>
        Result<List<ParameterFeatureEffectsListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ParameterFeatureEffectsListDto(x.Id, x.Guid, x.Revision, x.Parent, x.LevelNo, x.Code, x.IsLastLevel, x.Title, x.Score, x.TotalCode, x.PollutantTitle, x.MeasuringUnit, x.AcceptableLimit)).ToListAsync());

    public async Task<Result<ParameterFeatureEffectsDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ParameterFeatureEffectsDetailDto(x.Id, x.Guid, x.Revision, x.Parent, x.LevelNo, x.Code, x.IsLastLevel, x.Title, x.Score, x.TotalCode, x.PollutantTitle, x.MeasuringUnit, x.AcceptableLimit)).SingleOrDefaultAsync();
        return dto == null ? Result<ParameterFeatureEffectsDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ParameterFeatureEffectsDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ParameterFeatureEffectsComboDto>>> IQueryHandlerAsync<Result<List<ParameterFeatureEffectsComboDto>>>.Handle() =>
        Result<List<ParameterFeatureEffectsComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ParameterFeatureEffectsComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
