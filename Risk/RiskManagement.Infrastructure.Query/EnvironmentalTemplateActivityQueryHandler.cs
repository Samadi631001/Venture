using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalTemplateActivityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalTemplateActivityListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalTemplateActivityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalTemplateActivityComboDto>>>
{
    private IQueryable<EnvironmentalTemplateActivity> Items => context.EnvironmentalTemplateActivities.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalTemplateActivityListDto>>> Handle() =>
        Result<List<EnvironmentalTemplateActivityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalTemplateActivityListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                EnvironmentalActivityId = x.EnvironmentalActivityId,
                EnvironmentalTemplateUnitId = x.EnvironmentalTemplateUnitId,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<EnvironmentalTemplateActivityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalTemplateActivityDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                EnvironmentalActivityId = x.EnvironmentalActivityId,
                EnvironmentalTemplateUnitId = x.EnvironmentalTemplateUnitId,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalTemplateActivityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalTemplateActivityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalTemplateActivityComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalTemplateActivityComboDto>>>.Handle() =>
        Result<List<EnvironmentalTemplateActivityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalTemplateActivityComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
