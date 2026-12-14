using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Domain.EnvironmentalTemplateAspectAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalTemplateAspectQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalTemplateAspectListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalTemplateAspectDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalTemplateAspectComboDto>>>
{
    private IQueryable<EnvironmentalTemplateAspect> Items => context.EnvironmentalTemplateAspects.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalTemplateAspectListDto>>> Handle() =>
        Result<List<EnvironmentalTemplateAspectListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalTemplateAspectListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                TableId = x.TableId,
                EnvironmentalTemplateActivityId = x.EnvironmentalTemplateActivityId,
                ProcessType = x.ProcessType
            }).ToListAsync());

    public async Task<Result<EnvironmentalTemplateAspectDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalTemplateAspectDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                TableId = x.TableId,
                EnvironmentalTemplateActivityId = x.EnvironmentalTemplateActivityId,
                ProcessType = x.ProcessType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalTemplateAspectDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalTemplateAspectDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalTemplateAspectComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalTemplateAspectComboDto>>>.Handle() =>
        Result<List<EnvironmentalTemplateAspectComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalTemplateAspectComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
