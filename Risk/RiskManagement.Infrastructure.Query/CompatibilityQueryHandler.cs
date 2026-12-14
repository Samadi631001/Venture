using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Compatibility;
using RiskManagement.Domain.CompatibilityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class CompatibilityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<CompatibilityListDto>>>,
      IQueryHandlerAsync<Result<CompatibilityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<CompatibilityComboDto>>>
{
    private IQueryable<Compatibility> Items => context.Compatibilities.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<CompatibilityListDto>>> Handle() =>
        Result<List<CompatibilityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new CompatibilityListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                CompatibilityDescription = x.CompatibilityDescription,
                CompatibilityNumber = x.CompatibilityNumber,
                VentureColumnId = x.VentureColumnId,
                VentureType = x.VentureType
            }).ToListAsync());

    public async Task<Result<CompatibilityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new CompatibilityDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                CompatibilityDescription = x.CompatibilityDescription,
                CompatibilityNumber = x.CompatibilityNumber,
                VentureColumnId = x.VentureColumnId,
                VentureType = x.VentureType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<CompatibilityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<CompatibilityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<CompatibilityComboDto>>> IQueryHandlerAsync<Result<List<CompatibilityComboDto>>>.Handle() =>
        Result<List<CompatibilityComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new CompatibilityComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.CompatibilityDescription ?? x.Id.ToString()
            }).ToListAsync());
}
