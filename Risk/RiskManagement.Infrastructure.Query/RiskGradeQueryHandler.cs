using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskGrade;
using RiskManagement.Domain.RiskGradeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskGradeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskGradeMatrixDto>>>,
      IQueryHandlerAsync<Result<List<RiskGradeListDto>>>,
      IQueryHandlerAsync<Result<RiskGradeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskGradeComboDto>>>
{
    private IQueryable<RiskGrade> Items => context.RiskGrades.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskGradeListDto>>> Handle() =>
        Result<List<RiskGradeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskGradeListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ProbabilityId = x.ProbabilityId,
                RiskSeverityId = x.RiskSeverityId,
                ConsequenceId = x.ConsequenceId
            }).ToListAsync());

    public async Task<Result<RiskGradeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskGradeDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ProbabilityId = x.ProbabilityId,
                RiskSeverityId = x.RiskSeverityId,
                ConsequenceId = x.ConsequenceId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskGradeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskGradeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskGradeComboDto>>> IQueryHandlerAsync<Result<List<RiskGradeComboDto>>>.Handle() =>
        Result<List<RiskGradeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskGradeComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());

    async Task<Result<List<RiskGradeMatrixDto>>> IQueryHandlerAsync<Result<List<RiskGradeMatrixDto>>>.Handle()
    {
        var matrix = from grade in Items
                     join p in context.Probabilities on grade.ProbabilityId equals p.Id
                     join c in context.Consequences on grade.ConsequenceId equals c.Id
                     join f in context.RiskSeverities on grade.RiskSeverityId equals f.Id
                     where p.PositionGuid == current.PositionGuid && c.PositionGuid == current.PositionGuid
                        && f.PositionGuid == current.PositionGuid
                     orderby p.Abbreviation, c.Number
                     select new RiskGradeMatrixDto
            {
                Guid = grade.Guid,
                ProbabilityGuid = p.Guid,
                Probability = p.Title,
                ConsequenceGuid = c.Guid,
                Consequence = c.Title,
                RiskSeverityGuid = f.Guid,
                RiskSeverity = f.Description,
                Abbreviation = f.Abbreviation
            };
        return Result<List<RiskGradeMatrixDto>>.EmptyMessage(await matrix.ToListAsync());
    }
}
