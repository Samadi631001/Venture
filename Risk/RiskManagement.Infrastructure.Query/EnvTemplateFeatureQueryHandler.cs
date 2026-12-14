using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateFeature;
using RiskManagement.Domain.EnvTemplateFeatureAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvTemplateFeatureQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvTemplateFeatureListDto>>>,
      IQueryHandlerAsync<Result<EnvTemplateFeatureDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvTemplateFeatureComboDto>>>
{
    private IQueryable<EnvTemplateFeature> Items => context.EnvTemplateFeatureRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvTemplateFeatureListDto>>> Handle() =>
        Result<List<EnvTemplateFeatureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvTemplateFeatureListDto(x.Id, x.Guid, x.Revision, x.TableFkey, x.EnvTemplateActivityFkey, x.PType)).ToListAsync());

    public async Task<Result<EnvTemplateFeatureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvTemplateFeatureDetailDto(x.Id, x.Guid, x.Revision, x.TableFkey, x.EnvTemplateActivityFkey, x.PType)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvTemplateFeatureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvTemplateFeatureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvTemplateFeatureComboDto>>> IQueryHandlerAsync<Result<List<EnvTemplateFeatureComboDto>>>.Handle() =>
        Result<List<EnvTemplateFeatureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvTemplateFeatureComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
