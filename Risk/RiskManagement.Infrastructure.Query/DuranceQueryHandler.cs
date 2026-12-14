using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Durance;
using RiskManagement.Domain.DuranceAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class DuranceQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<DuranceListDto>>>,
      IQueryHandlerAsync<Result<DuranceDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<DuranceComboDto>>>
{
    private IQueryable<Durance> Items => context.DuranceRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<DuranceListDto>>> Handle() =>
        Result<List<DuranceListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DuranceListDto(x.Id, x.Guid, x.Revision, x.DuranceDesc, x.DuranceNo, x.VentureType)).ToListAsync());

    public async Task<Result<DuranceDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new DuranceDetailDto(x.Id, x.Guid, x.Revision, x.DuranceDesc, x.DuranceNo, x.VentureType)).SingleOrDefaultAsync();
        return dto == null ? Result<DuranceDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<DuranceDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<DuranceComboDto>>> IQueryHandlerAsync<Result<List<DuranceComboDto>>>.Handle() =>
        Result<List<DuranceComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DuranceComboDto(x.Id, x.Guid, x.DuranceDesc ?? x.Id.ToString())).ToListAsync());
}
