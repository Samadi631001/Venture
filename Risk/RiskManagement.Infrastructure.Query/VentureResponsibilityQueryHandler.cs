using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibility;
using RiskManagement.Domain.VentureResponsibilityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureResponsibilityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureResponsibilityListDto>>>,
      IQueryHandlerAsync<Result<VentureResponsibilityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureResponsibilityComboDto>>>
{
    private IQueryable<VentureResponsibility> Items => context.VentureResponsibilities.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureResponsibilityListDto>>> Handle() =>
        Result<List<VentureResponsibilityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponsibilityListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision
            }).ToListAsync());

    public async Task<Result<VentureResponsibilityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureResponsibilityDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureResponsibilityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureResponsibilityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureResponsibilityComboDto>>> IQueryHandlerAsync<Result<List<VentureResponsibilityComboDto>>>.Handle() =>
        Result<List<VentureResponsibilityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponsibilityComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
