using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardPeriod;
using RiskManagement.Domain.JobHazardPeriodAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class JobHazardPeriodQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<JobHazardPeriodListDto>>>,
      IQueryHandlerAsync<Result<JobHazardPeriodDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<JobHazardPeriodComboDto>>>
{
    private IQueryable<JobHazardPeriod> Items => context.JobHazardPeriods.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<JobHazardPeriodListDto>>> Handle() =>
        Result<List<JobHazardPeriodListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardPeriodListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                ClosePeriod = x.ClosePeriod,
                PeriodDescription = x.PeriodDescription,
                IsVisible = x.IsVisible,
                JobHazardPeriodId = x.JobHazardPeriodId
            }).ToListAsync());

    public async Task<Result<JobHazardPeriodDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new JobHazardPeriodDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                ClosePeriod = x.ClosePeriod,
                PeriodDescription = x.PeriodDescription,
                IsVisible = x.IsVisible,
                JobHazardPeriodId = x.JobHazardPeriodId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<JobHazardPeriodDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<JobHazardPeriodDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<JobHazardPeriodComboDto>>> IQueryHandlerAsync<Result<List<JobHazardPeriodComboDto>>>.Handle() =>
        Result<List<JobHazardPeriodComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new JobHazardPeriodComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.PeriodDescription ?? x.Id.ToString()
            }).ToListAsync());
}
