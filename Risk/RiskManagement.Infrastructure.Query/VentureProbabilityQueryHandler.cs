using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureProbability;
using RiskManagement.Domain.VentureProbabilityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureProbabilityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureProbabilityListDto>>>,
      IQueryHandlerAsync<Result<VentureProbabilityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureProbabilityComboDto>>>
{
    private IQueryable<VentureProbability> Items => context.VentureProbabilityRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureProbabilityListDto>>> Handle() =>
        Result<List<VentureProbabilityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureProbabilityListDto(x.Id, x.Guid, x.Revision, x.ProbabilityDesc, x.ProbabilityNo, x.VentureColumnNameId, x.VentureType)).ToListAsync());

    public async Task<Result<VentureProbabilityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureProbabilityDetailDto(x.Id, x.Guid, x.Revision, x.ProbabilityDesc, x.ProbabilityNo, x.VentureColumnNameId, x.VentureType)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureProbabilityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureProbabilityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureProbabilityComboDto>>> IQueryHandlerAsync<Result<List<VentureProbabilityComboDto>>>.Handle() =>
        Result<List<VentureProbabilityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureProbabilityComboDto(x.Id, x.Guid, x.ProbabilityDesc ?? x.Id.ToString())).ToListAsync());
}
