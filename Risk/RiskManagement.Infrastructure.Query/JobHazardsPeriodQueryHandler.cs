using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsPeriod;
using RiskManagement.Domain.JobHazardsPeriodAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardsPeriodQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardsPeriodListDto>>>,
      IQueryHandlerAsync<Result<JobHazardsPeriodDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardsPeriodComboDto>>>
{
    private IQueryable<JobHazardsPeriod> Items => context.JobHazardsPeriodRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardsPeriodListDto>>> Handle() =>
        Result<List<JobHazardsPeriodListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsPeriodListDto(x.Id, x.Guid, x.Revision, x.StartDate, x.EndDate, x.ClosePeriod, x.PeriodDesc, x.IsDisplay, x.JobHazardsPeriodId)).ToListAsync());

    public async Task<Result<JobHazardsPeriodDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardsPeriodDetailDto(x.Id, x.Guid, x.Revision, x.StartDate, x.EndDate, x.ClosePeriod, x.PeriodDesc, x.IsDisplay, x.JobHazardsPeriodId)).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardsPeriodDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardsPeriodDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardsPeriodComboDto>>> IQueryHandlerAsync<Result<List<JobHazardsPeriodComboDto>>>.Handle() =>
        Result<List<JobHazardsPeriodComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardsPeriodComboDto(x.Id, x.Guid, x.PeriodDesc ?? x.Id.ToString())).ToListAsync());
}
