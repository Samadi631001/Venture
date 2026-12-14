using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Compatibility;
using RiskManagement.Domain.CompatibilityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class CompatibilityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<CompatibilityListDto>>>,
      IQueryHandlerAsync<Result<CompatibilityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<CompatibilityComboDto>>>
{
    private IQueryable<Compatibility> Items => context.CompatibilityRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<CompatibilityListDto>>> Handle() =>
        Result<List<CompatibilityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new CompatibilityListDto(x.Id, x.Guid, x.Revision, x.CompatibilityDesc, x.CompatibilityNo, x.VentureColumnNameId, x.VentureType)).ToListAsync());

    public async Task<Result<CompatibilityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new CompatibilityDetailDto(x.Id, x.Guid, x.Revision, x.CompatibilityDesc, x.CompatibilityNo, x.VentureColumnNameId, x.VentureType)).SingleOrDefaultAsync();
        return dto == null ? Result<CompatibilityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<CompatibilityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<CompatibilityComboDto>>> IQueryHandlerAsync<Result<List<CompatibilityComboDto>>>.Handle() =>
        Result<List<CompatibilityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new CompatibilityComboDto(x.Id, x.Guid, x.CompatibilityDesc ?? x.Id.ToString())).ToListAsync());
}
