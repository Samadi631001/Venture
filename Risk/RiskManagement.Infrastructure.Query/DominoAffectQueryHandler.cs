using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DominoAffect;
using RiskManagement.Domain.DominoAffectAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class DominoAffectQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<DominoAffectListDto>>>,
      IQueryHandlerAsync<Result<DominoAffectDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<DominoAffectComboDto>>>
{
    private IQueryable<DominoAffect> Items => context.DominoAffectRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<DominoAffectListDto>>> Handle() =>
        Result<List<DominoAffectListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DominoAffectListDto(x.Id, x.Guid, x.Revision, x.Title, x.Score, x.VentureType)).ToListAsync());

    public async Task<Result<DominoAffectDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new DominoAffectDetailDto(x.Id, x.Guid, x.Revision, x.Title, x.Score, x.VentureType)).SingleOrDefaultAsync();
        return dto == null ? Result<DominoAffectDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<DominoAffectDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<DominoAffectComboDto>>> IQueryHandlerAsync<Result<List<DominoAffectComboDto>>>.Handle() =>
        Result<List<DominoAffectComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DominoAffectComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
