using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ForceRisk;
using RiskManagement.Domain.ForceRiskAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ForceRiskQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ForceRiskListDto>>>,
      IQueryHandlerAsync<Result<ForceRiskDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ForceRiskComboDto>>>
{
    private IQueryable<ForceRisk> Items => context.ForceRiskRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ForceRiskListDto>>> Handle() =>
        Result<List<ForceRiskListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ForceRiskListDto(x.Id, x.Guid, x.Revision, x.Desc, x.Abbreviation, x.ApproachFkey, x.IsFormIdentity)).ToListAsync());

    public async Task<Result<ForceRiskDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ForceRiskDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.Abbreviation, x.ApproachFkey, x.IsFormIdentity)).SingleOrDefaultAsync();
        return dto == null ? Result<ForceRiskDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ForceRiskDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ForceRiskComboDto>>> IQueryHandlerAsync<Result<List<ForceRiskComboDto>>>.Handle() =>
        Result<List<ForceRiskComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ForceRiskComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
