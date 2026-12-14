using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Consequence;
using RiskManagement.Domain.ConsequenceAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ConsequenceQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ConsequenceListDto>>>,
      IQueryHandlerAsync<Result<ConsequenceDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ConsequenceComboDto>>>
{
    private IQueryable<Consequence> Items => context.Consequences.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ConsequenceListDto>>> Handle() =>
        Result<List<ConsequenceListDto>>.EmptyMessage(await Items.OrderBy(x => x.Title)
            .Select(x => new ConsequenceListDto
            {
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Number = x.Number,
                LatinDesc = x.LatinDesc,
                Comment = x.Comment,
                IsActive = x.IsActive,
                Created = x.Created
            }).ToListAsync());

    public async Task<Result<ConsequenceDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ConsequenceDetailDto
            {
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Number = x.Number,
                LatinDesc = x.LatinDesc,
                Comment = x.Comment,
                IsActive = x.IsActive,
                Created = x.Created
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ConsequenceDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ConsequenceDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ConsequenceComboDto>>> IQueryHandlerAsync<Result<List<ConsequenceComboDto>>>.Handle() =>
        Result<List<ConsequenceComboDto>>.EmptyMessage(await Items.Where(x => x.IsActive == 1).OrderBy(x => x.Title)
            .Select(x => new ConsequenceComboDto
            {
                Guid = x.Guid,
                Title = x.Title,
                Id = x.Id
            }).ToListAsync());
}
