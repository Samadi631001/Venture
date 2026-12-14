using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateActivity;
using RiskManagement.Domain.EnvTemplateActivityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvTemplateActivityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvTemplateActivityListDto>>>,
      IQueryHandlerAsync<Result<EnvTemplateActivityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvTemplateActivityComboDto>>>
{
    private IQueryable<EnvTemplateActivity> Items => context.EnvTemplateActivityRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvTemplateActivityListDto>>> Handle() =>
        Result<List<EnvTemplateActivityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvTemplateActivityListDto(x.Id, x.Guid, x.Revision, x.EnvActivityFkey, x.EnvTemplateOfficeFkey, x.UnitGuid)).ToListAsync());

    public async Task<Result<EnvTemplateActivityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvTemplateActivityDetailDto(x.Id, x.Guid, x.Revision, x.EnvActivityFkey, x.EnvTemplateOfficeFkey, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvTemplateActivityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvTemplateActivityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvTemplateActivityComboDto>>> IQueryHandlerAsync<Result<List<EnvTemplateActivityComboDto>>>.Handle() =>
        Result<List<EnvTemplateActivityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvTemplateActivityComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
