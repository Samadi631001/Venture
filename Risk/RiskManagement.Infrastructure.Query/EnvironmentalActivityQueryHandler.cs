using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalActivity;
using RiskManagement.Domain.EnvironmentalActivityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalActivityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalActivityListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalActivityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalActivityComboDto>>>
{
    private IQueryable<EnvironmentalActivity> Items => context.EnvironmentalActivities.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalActivityListDto>>> Handle() =>
        Result<List<EnvironmentalActivityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalActivityListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Exception = x.Exception,
                ProcessType = x.ProcessType
            }).ToListAsync());

    public async Task<Result<EnvironmentalActivityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalActivityDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Exception = x.Exception,
                ProcessType = x.ProcessType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalActivityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalActivityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalActivityComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalActivityComboDto>>>.Handle() =>
        Result<List<EnvironmentalActivityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalActivityComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
