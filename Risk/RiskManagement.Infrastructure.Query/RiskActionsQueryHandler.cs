using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskActions;
using RiskManagement.Domain.RiskActionsAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskActionsQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskActionsListDto>>>,
      IQueryHandlerAsync<Result<RiskActionsDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskActionsComboDto>>>
{
    private IQueryable<RiskActions> Items => context.RiskActionsRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskActionsListDto>>> Handle() =>
        Result<List<RiskActionsListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskActionsListDto(x.Id, x.Guid, x.Revision, x.Desc, x.RiskDtlFkey, x.State)).ToListAsync());

    public async Task<Result<RiskActionsDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskActionsDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.RiskDtlFkey, x.State)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskActionsDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskActionsDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskActionsComboDto>>> IQueryHandlerAsync<Result<List<RiskActionsComboDto>>>.Handle() =>
        Result<List<RiskActionsComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskActionsComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
