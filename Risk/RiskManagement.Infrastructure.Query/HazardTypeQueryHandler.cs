using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.HazardType;
using RiskManagement.Domain.HazardTypeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class HazardTypeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<HazardTypeListDto>>>,
      IQueryHandlerAsync<Result<HazardTypeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<HazardTypeComboDto>>>
{
    private IQueryable<HazardType> Items => context.HazardTypeRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<HazardTypeListDto>>> Handle() =>
        Result<List<HazardTypeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new HazardTypeListDto(x.Id, x.Guid, x.Revision, x.Title)).ToListAsync());

    public async Task<Result<HazardTypeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new HazardTypeDetailDto(x.Id, x.Guid, x.Revision, x.Title)).SingleOrDefaultAsync();
        return dto == null ? Result<HazardTypeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<HazardTypeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<HazardTypeComboDto>>> IQueryHandlerAsync<Result<List<HazardTypeComboDto>>>.Handle() =>
        Result<List<HazardTypeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new HazardTypeComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
