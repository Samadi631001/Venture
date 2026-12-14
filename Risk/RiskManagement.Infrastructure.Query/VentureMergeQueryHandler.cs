using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureMerge;
using RiskManagement.Domain.VentureMergeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureMergeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureMergeListDto>>>,
      IQueryHandlerAsync<Result<VentureMergeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureMergeComboDto>>>
{
    private IQueryable<VentureMerge> Items => context.VentureMergeRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureMergeListDto>>> Handle() =>
        Result<List<VentureMergeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureMergeListDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.Fkey, x.CreationDate, x.LastFlwProcBoxFkey)).ToListAsync());

    public async Task<Result<VentureMergeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureMergeDetailDto(x.Id, x.Guid, x.Revision, x.VentureFkey, x.Fkey, x.CreationDate, x.LastFlwProcBoxFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureMergeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureMergeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureMergeComboDto>>> IQueryHandlerAsync<Result<List<VentureMergeComboDto>>>.Handle() =>
        Result<List<VentureMergeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureMergeComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
