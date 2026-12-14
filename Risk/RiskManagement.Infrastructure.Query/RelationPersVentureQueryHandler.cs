using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RelationPersVenture;
using RiskManagement.Domain.RelationPersVentureAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RelationPersVentureQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RelationPersVentureListDto>>>,
      IQueryHandlerAsync<Result<RelationPersVentureDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RelationPersVentureComboDto>>>
{
    private IQueryable<RelationPersVenture> Items => context.RelationPersVentureRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RelationPersVentureListDto>>> Handle() =>
        Result<List<RelationPersVentureListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RelationPersVentureListDto(x.Id, x.Guid, x.Revision)).ToListAsync());

    public async Task<Result<RelationPersVentureDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RelationPersVentureDetailDto(x.Id, x.Guid, x.Revision)).SingleOrDefaultAsync();
        return dto == null ? Result<RelationPersVentureDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RelationPersVentureDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RelationPersVentureComboDto>>> IQueryHandlerAsync<Result<List<RelationPersVentureComboDto>>>.Handle() =>
        Result<List<RelationPersVentureComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RelationPersVentureComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
