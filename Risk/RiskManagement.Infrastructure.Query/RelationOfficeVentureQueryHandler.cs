using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RelationOfficeVenture;
using RiskManagement.Domain.RelationOfficeVentureAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RelationOfficeVentureQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RelationOfficeVentureListDto>>>,
      IQueryHandlerAsync<Result<RelationOfficeVentureDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RelationOfficeVentureComboDto>>>
{
    private IQueryable<RelationOfficeVenture> Items => context.RelationOfficeVentureRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RelationOfficeVentureListDto>>> Handle() =>
        Result<List<RelationOfficeVentureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RelationOfficeVentureListDto(x.Id, x.Guid, x.Revision, x.RelationPersVentureFkey, x.UnitGuid)).ToListAsync());

    public async Task<Result<RelationOfficeVentureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RelationOfficeVentureDetailDto(x.Id, x.Guid, x.Revision, x.RelationPersVentureFkey, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<RelationOfficeVentureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RelationOfficeVentureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RelationOfficeVentureComboDto>>> IQueryHandlerAsync<Result<List<RelationOfficeVentureComboDto>>>.Handle() =>
        Result<List<RelationOfficeVentureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RelationOfficeVentureComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
