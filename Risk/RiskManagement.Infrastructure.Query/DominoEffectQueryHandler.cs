using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.DominoEffect;
using RiskManagement.Domain.DominoEffectAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class DominoEffectQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<DominoEffectListDto>>>,
      IQueryHandlerAsync<Result<DominoEffectDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<DominoEffectComboDto>>>
{
    private IQueryable<DominoEffect> Items => context.DominoEffects.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<DominoEffectListDto>>> Handle() =>
        Result<List<DominoEffectListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DominoEffectListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Score = x.Score,
                VentureType = x.VentureType
            }).ToListAsync());

    public async Task<Result<DominoEffectDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new DominoEffectDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Score = x.Score,
                VentureType = x.VentureType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<DominoEffectDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<DominoEffectDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<DominoEffectComboDto>>> IQueryHandlerAsync<Result<List<DominoEffectComboDto>>>.Handle() =>
        Result<List<DominoEffectComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new DominoEffectComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
