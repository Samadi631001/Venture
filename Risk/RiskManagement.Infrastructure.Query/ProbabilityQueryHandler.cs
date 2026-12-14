using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Probability;
using RiskManagement.Domain.ProbabilityAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ProbabilityQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ProbabilityListDto>>>,
      IQueryHandlerAsync<Result<ProbabilityDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ProbabilityComboDto>>>
{
    private IQueryable<Probability> Items => context.Probabilities.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ProbabilityListDto>>> Handle() =>
        Result<List<ProbabilityListDto>>.EmptyMessage(await Items.OrderBy(x => x.Title)
            .Select(x => new ProbabilityListDto
            {
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Abbreviation = x.Abbreviation,
                LatinDesc = x.LatinDesc,
                Comment = x.Comment,
                IsActive = x.IsActive,
                Created = x.Created
            }).ToListAsync());

    public async Task<Result<ProbabilityDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ProbabilityDetailDto
            {
                Guid = x.Guid,
                Revision = x.Revision,
                Title = x.Title,
                Abbreviation = x.Abbreviation,
                LatinDesc = x.LatinDesc,
                Comment = x.Comment,
                IsActive = x.IsActive,
                Created = x.Created
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ProbabilityDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ProbabilityDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ProbabilityComboDto>>> IQueryHandlerAsync<Result<List<ProbabilityComboDto>>>.Handle() =>
        Result<List<ProbabilityComboDto>>.EmptyMessage(await Items.Where(x => x.IsActive == 1).OrderBy(x => x.Title)
            .Select(x => new ProbabilityComboDto
            {
                Guid = x.Guid,
                Title = x.Title,
                Id = x.Id
            }).ToListAsync());
}
