using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePeriod;
using RiskManagement.Domain.VenturePeriodAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VenturePeriodQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VenturePeriodListDto>>>,
      IQueryHandlerAsync<Result<VenturePeriodDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VenturePeriodComboDto>>>
{
    private IQueryable<VenturePeriod> Items => context.VenturePeriodRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VenturePeriodListDto>>> Handle() =>
        Result<List<VenturePeriodListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VenturePeriodListDto(x.Id, x.Guid, x.Revision, x.StartDate, x.EndDate, x.ClosePeriod, x.PeriodDesc, x.IsDisplay, x.Fkey)).ToListAsync());

    public async Task<Result<VenturePeriodDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VenturePeriodDetailDto(x.Id, x.Guid, x.Revision, x.StartDate, x.EndDate, x.ClosePeriod, x.PeriodDesc, x.IsDisplay, x.Fkey)).SingleOrDefaultAsync();
        return dto == null ? Result<VenturePeriodDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VenturePeriodDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VenturePeriodComboDto>>> IQueryHandlerAsync<Result<List<VenturePeriodComboDto>>>.Handle() =>
        Result<List<VenturePeriodComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VenturePeriodComboDto(x.Id, x.Guid, x.PeriodDesc ?? x.Id.ToString())).ToListAsync());
}
