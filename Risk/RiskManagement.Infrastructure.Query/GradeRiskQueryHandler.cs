using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.GradeRisk;
using RiskManagement.Domain.GradeRiskAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class GradeRiskQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<GradeRiskMatrixDto>>>,
      IQueryHandlerAsync<Result<List<GradeRiskListDto>>>,
      IQueryHandlerAsync<Result<GradeRiskDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<GradeRiskComboDto>>>
{
    private IQueryable<GradeRisk> Items => context.GradeRiskRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<GradeRiskListDto>>> Handle() =>
        Result<List<GradeRiskListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new GradeRiskListDto(x.Id, x.Guid, x.Revision, x.ProbabilityFkey, x.ForceRiskFkey, x.ConsequenceFkey)).ToListAsync());

    public async Task<Result<GradeRiskDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new GradeRiskDetailDto(x.Id, x.Guid, x.Revision, x.ProbabilityFkey, x.ForceRiskFkey, x.ConsequenceFkey)).SingleOrDefaultAsync();
        return dto == null ? Result<GradeRiskDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<GradeRiskDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<GradeRiskComboDto>>> IQueryHandlerAsync<Result<List<GradeRiskComboDto>>>.Handle() =>
        Result<List<GradeRiskComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new GradeRiskComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());

    async Task<Result<List<GradeRiskMatrixDto>>> IQueryHandlerAsync<Result<List<GradeRiskMatrixDto>>>.Handle()
    {
        var matrix = from grade in Items
                     join p in context.Probabilities on grade.ProbabilityFkey equals p.Id
                     join c in context.Consequences on grade.ConsequenceFkey equals c.Id
                     join f in context.ForceRiskRows on grade.ForceRiskFkey equals f.Id
                     where p.PositionGuid == current.PositionGuid && c.PositionGuid == current.PositionGuid
                        && f.PositionGuid == current.PositionGuid
                     orderby p.Abbreviation, c.Number
                     select new GradeRiskMatrixDto(grade.Guid, p.Guid, p.Title, c.Guid, c.Title,
                         f.Guid, f.Desc, f.Abbreviation);
        return Result<List<GradeRiskMatrixDto>>.EmptyMessage(await matrix.ToListAsync());
    }
}
