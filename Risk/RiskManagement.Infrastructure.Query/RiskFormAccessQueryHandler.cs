using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormAccess;
using RiskManagement.Domain.RiskFormAccessAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskFormAccessQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskFormAccessListDto>>>,
      IQueryHandlerAsync<Result<RiskFormAccessDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskFormAccessComboDto>>>
{
    private IQueryable<RiskFormAccess> Items => context.RiskFormAccessRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskFormAccessListDto>>> Handle() =>
        Result<List<RiskFormAccessListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskFormAccessListDto(x.Id, x.Guid, x.Revision, x.RiskFormsFkey)).ToListAsync());

    public async Task<Result<RiskFormAccessDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskFormAccessDetailDto(x.Id, x.Guid, x.Revision, x.RiskFormsFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<RiskFormAccessDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskFormAccessDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskFormAccessComboDto>>> IQueryHandlerAsync<Result<List<RiskFormAccessComboDto>>>.Handle() =>
        Result<List<RiskFormAccessComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskFormAccessComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
