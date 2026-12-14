using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibleUnit;
using RiskManagement.Domain.VentureResponsibleUnitAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureResponsibleUnitQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureResponsibleUnitListDto>>>,
      IQueryHandlerAsync<Result<VentureResponsibleUnitDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureResponsibleUnitComboDto>>>
{
    private IQueryable<VentureResponsibleUnit> Items => context.VentureResponsibleUnits.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureResponsibleUnitListDto>>> Handle() =>
        Result<List<VentureResponsibleUnitListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponsibleUnitListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureResponsibilityId = x.VentureResponsibilityId,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<VentureResponsibleUnitDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureResponsibleUnitDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureResponsibilityId = x.VentureResponsibilityId,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureResponsibleUnitDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureResponsibleUnitDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureResponsibleUnitComboDto>>> IQueryHandlerAsync<Result<List<VentureResponsibleUnitComboDto>>>.Handle() =>
        Result<List<VentureResponsibleUnitComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponsibleUnitComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
