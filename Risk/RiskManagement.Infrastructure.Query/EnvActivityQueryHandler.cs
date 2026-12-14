using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvActivity;
using RiskManagement.Domain.EnvActivityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvActivityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvActivityListDto>>>,
      IQueryHandlerAsync<Result<EnvActivityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvActivityComboDto>>>
{
    private IQueryable<EnvActivity> Items => context.EnvActivityRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvActivityListDto>>> Handle() =>
        Result<List<EnvActivityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvActivityListDto(x.Id, x.Guid, x.Revision, x.Desc, x.Exception, x.Ptype)).ToListAsync());

    public async Task<Result<EnvActivityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvActivityDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.Exception, x.Ptype)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvActivityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvActivityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvActivityComboDto>>> IQueryHandlerAsync<Result<List<EnvActivityComboDto>>>.Handle() =>
        Result<List<EnvActivityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvActivityComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
