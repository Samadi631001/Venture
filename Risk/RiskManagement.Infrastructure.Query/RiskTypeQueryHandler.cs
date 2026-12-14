using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskType;
using RiskManagement.Domain.RiskTypeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskTypeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskTypeListDto>>>,
      IQueryHandlerAsync<Result<RiskTypeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskTypeComboDto>>>
{
    private IQueryable<RiskType> Items => context.RiskTypes.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskTypeListDto>>> Handle() =>
        Result<List<RiskTypeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Title)
            .Select(x => new RiskTypeListDto
            {
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                UnitGuid = x.UnitGuid,
                IsActive = x.IsActive,
                Created = x.Created
            }).ToListAsync());

    public async Task<Result<RiskTypeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskTypeDetailDto
            {
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                UnitGuid = x.UnitGuid,
                IsActive = x.IsActive,
                Created = x.Created
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskTypeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskTypeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskTypeComboDto>>> IQueryHandlerAsync<Result<List<RiskTypeComboDto>>>.Handle() =>
        Result<List<RiskTypeComboDto>>.EmptyMessage(await Items.Where(x => x.IsActive == 1).OrderBy(x => x.Title)
            .Select(x => new RiskTypeComboDto
            {
                Guid = x.Guid,
                Title = x.Title,
                Id = x.Id
            }).ToListAsync());
}
