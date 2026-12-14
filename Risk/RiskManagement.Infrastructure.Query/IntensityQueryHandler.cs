using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Intensity;
using RiskManagement.Domain.IntensityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class IntensityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<IntensityListDto>>>,
      IQueryHandlerAsync<Result<IntensityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<IntensityComboDto>>>
{
    private IQueryable<Intensity> Items => context.IntensityRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<IntensityListDto>>> Handle() =>
        Result<List<IntensityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IntensityListDto(x.Id, x.Guid, x.Revision, x.IntensityFactor, x.IntensityTitle, x.IntensityRange, x.VentureColumnNameId, x.VentureType)).ToListAsync());

    public async Task<Result<IntensityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new IntensityDetailDto(x.Id, x.Guid, x.Revision, x.IntensityFactor, x.IntensityTitle, x.IntensityRange, x.VentureColumnNameId, x.VentureType)).SingleOrDefaultAsync();
        return dto == null ? Result<IntensityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<IntensityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<IntensityComboDto>>> IQueryHandlerAsync<Result<List<IntensityComboDto>>>.Handle() =>
        Result<List<IntensityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IntensityComboDto(x.Id, x.Guid, x.IntensityTitle ?? x.Id.ToString())).ToListAsync());
}
