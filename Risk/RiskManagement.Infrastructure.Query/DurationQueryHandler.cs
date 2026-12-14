using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Duration;
using RiskManagement.Domain.DurationAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class DurationQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<DurationListDto>>>,
      IQueryHandlerAsync<Result<DurationDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<DurationComboDto>>>
{
    private IQueryable<Duration> Items => context.Durations.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<DurationListDto>>> Handle() =>
        Result<List<DurationListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DurationListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                DurationDescription = x.DurationDescription,
                DurationNumber = x.DurationNumber,
                VentureType = x.VentureType
            }).ToListAsync());

    public async Task<Result<DurationDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new DurationDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                DurationDescription = x.DurationDescription,
                DurationNumber = x.DurationNumber,
                VentureType = x.VentureType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<DurationDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<DurationDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<DurationComboDto>>> IQueryHandlerAsync<Result<List<DurationComboDto>>>.Handle() =>
        Result<List<DurationComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DurationComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.DurationDescription ?? x.Id.ToString()
            }).ToListAsync());
}
