using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureRelation;
using RiskManagement.Domain.VentureRelationAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureRelationQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureRelationListDto>>>,
      IQueryHandlerAsync<Result<VentureRelationDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureRelationComboDto>>>
{
    private IQueryable<VentureRelation> Items => context.VentureRelations.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureRelationListDto>>> Handle() =>
        Result<List<VentureRelationListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureRelationListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RelationName = x.RelationName,
                UnitGuid = x.UnitGuid
            }).ToListAsync());

    public async Task<Result<VentureRelationDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureRelationDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                RelationName = x.RelationName,
                UnitGuid = x.UnitGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureRelationDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureRelationDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureRelationComboDto>>> IQueryHandlerAsync<Result<List<VentureRelationComboDto>>>.Handle() =>
        Result<List<VentureRelationComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureRelationComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.RelationName ?? x.Id.ToString()
            }).ToListAsync());
}
