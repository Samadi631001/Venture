using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffectLink;
using RiskManagement.Domain.EnvironmentalEffectLinkAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalEffectLinkQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalEffectLinkListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalEffectLinkDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalEffectLinkComboDto>>>
{
    private IQueryable<EnvironmentalEffectLink> Items => context.EnvironmentalEffectLinks.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalEffectLinkListDto>>> Handle() =>
        Result<List<EnvironmentalEffectLinkListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalEffectLinkListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                TableValueId = x.TableValueId,
                EnvironmentalAssessmentDetailId = x.EnvironmentalAssessmentDetailId,
                Type = x.Type
            }).ToListAsync());

    public async Task<Result<EnvironmentalEffectLinkDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalEffectLinkDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                TableValueId = x.TableValueId,
                EnvironmentalAssessmentDetailId = x.EnvironmentalAssessmentDetailId,
                Type = x.Type
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalEffectLinkDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalEffectLinkDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalEffectLinkComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalEffectLinkComboDto>>>.Handle() =>
        Result<List<EnvironmentalEffectLinkComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalEffectLinkComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
