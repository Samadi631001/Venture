using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Approach;
using RiskManagement.Domain.ApproachAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ApproachQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ApproachListDto>>>,
      IQueryHandlerAsync<Result<ApproachDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ApproachComboDto>>>
{
    private IQueryable<Approach> Items => context.ApproachRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ApproachListDto>>> Handle() =>
        Result<List<ApproachListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ApproachListDto(x.Id, x.Guid, x.Revision, x.Desc, x.PType)).ToListAsync());

    public async Task<Result<ApproachDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ApproachDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.PType)).SingleOrDefaultAsync();
        return dto == null ? Result<ApproachDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ApproachDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ApproachComboDto>>> IQueryHandlerAsync<Result<List<ApproachComboDto>>>.Handle() =>
        Result<List<ApproachComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ApproachComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
