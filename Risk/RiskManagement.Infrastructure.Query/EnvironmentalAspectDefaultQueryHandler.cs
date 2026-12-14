using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Domain.EnvironmentalAspectDefaultAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalAspectDefaultQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalAspectDefaultListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalAspectDefaultDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalAspectDefaultComboDto>>>
{
    private IQueryable<EnvironmentalAspectDefault> Items => context.EnvironmentalAspectDefaults.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalAspectDefaultListDto>>> Handle() =>
        Result<List<EnvironmentalAspectDefaultListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAspectDefaultListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Value = x.Value,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Series = x.Series
            }).ToListAsync());

    public async Task<Result<EnvironmentalAspectDefaultDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalAspectDefaultDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Value = x.Value,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Series = x.Series
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalAspectDefaultDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalAspectDefaultDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalAspectDefaultComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalAspectDefaultComboDto>>>.Handle() =>
        Result<List<EnvironmentalAspectDefaultComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalAspectDefaultComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
