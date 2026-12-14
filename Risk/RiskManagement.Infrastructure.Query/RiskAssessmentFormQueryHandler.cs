using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;
using RiskManagement.Domain.RiskAssessmentFormAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class RiskAssessmentFormQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<RiskAssessmentFormListDto>>>,
      IQueryHandlerAsync<Result<RiskAssessmentFormDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<RiskAssessmentFormComboDto>>>
{
    private IQueryable<RiskAssessmentForm> Items => context.RiskAssessmentForms.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<RiskAssessmentFormListDto>>> Handle() =>
        Result<List<RiskAssessmentFormListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAssessmentFormListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Name = x.Name
            }).ToListAsync());

    public async Task<Result<RiskAssessmentFormDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new RiskAssessmentFormDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Name = x.Name
            }).SingleOrDefaultAsync();
        return dto == null ? Result<RiskAssessmentFormDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<RiskAssessmentFormDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<RiskAssessmentFormComboDto>>> IQueryHandlerAsync<Result<List<RiskAssessmentFormComboDto>>>.Handle() =>
        Result<List<RiskAssessmentFormComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new RiskAssessmentFormComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Name ?? x.Id.ToString()
            }).ToListAsync());
}
