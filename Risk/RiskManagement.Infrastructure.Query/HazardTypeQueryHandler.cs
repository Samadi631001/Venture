using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<HazardType> Items => context.HazardTypes.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<HazardTypeListDto>>> Handle() =>
        Result<List<HazardTypeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new HazardTypeListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title
            }).ToListAsync());

    public async Task<Result<HazardTypeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new HazardTypeDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title
            }).SingleOrDefaultAsync();
        return dto == null ? Result<HazardTypeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<HazardTypeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<HazardTypeComboDto>>> IQueryHandlerAsync<Result<List<HazardTypeComboDto>>>.Handle() =>
        Result<List<HazardTypeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new HazardTypeComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
