using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskConversion;
using RiskManagement.Domain.RiskConversionAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskConversionQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskConversionListDto>>>,
      IQueryHandlerAsync<Result<RiskConversionDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskConversionComboDto>>>
{
    private IQueryable<RiskConversion> Items => context.RiskConversions.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskConversionListDto>>> Handle() =>
        Result<List<RiskConversionListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskConversionListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Type = x.Type,
                Description = x.Description,
                Probability = x.Probability,
                Consequence = x.Consequence,
                MitigationActions = x.MitigationActions,
                RiskHeaderId = x.RiskHeaderId,
                Comment = x.Comment,
                PriorMitigationActions = x.PriorMitigationActions
            }).ToListAsync());

    public async Task<Result<RiskConversionDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskConversionDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Type = x.Type,
                Description = x.Description,
                Probability = x.Probability,
                Consequence = x.Consequence,
                MitigationActions = x.MitigationActions,
                RiskHeaderId = x.RiskHeaderId,
                Comment = x.Comment,
                PriorMitigationActions = x.PriorMitigationActions
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskConversionDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskConversionDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskConversionComboDto>>> IQueryHandlerAsync<Result<List<RiskConversionComboDto>>>.Handle() =>
        Result<List<RiskConversionComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskConversionComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
