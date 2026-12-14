using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffect;
using RiskManagement.Domain.EnvironmentalEffectAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalEffectQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalEffectListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalEffectDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalEffectComboDto>>>
{
    private IQueryable<EnvironmentalEffect> Items => context.EnvironmentalEffects.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalEffectListDto>>> Handle() =>
        Result<List<EnvironmentalEffectListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalEffectListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                ProcessType = x.ProcessType
            }).ToListAsync());

    public async Task<Result<EnvironmentalEffectDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalEffectDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                ProcessType = x.ProcessType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalEffectDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalEffectDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalEffectComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalEffectComboDto>>>.Handle() =>
        Result<List<EnvironmentalEffectComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalEffectComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
