using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ProcessStep;
using RiskManagement.Domain.ProcessStepAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class ProcessStepQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<ProcessStepListDto>>>,
      IQueryHandlerAsync<Result<ProcessStepDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<ProcessStepComboDto>>>
{
    private IQueryable<ProcessStep> Items => context.ProcessSteps.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<ProcessStepListDto>>> Handle() =>
        Result<List<ProcessStepListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ProcessStepListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                FirstDescription = x.FirstDescription,
                SecondDescription = x.SecondDescription
            }).ToListAsync());

    public async Task<Result<ProcessStepDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new ProcessStepDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                FirstDescription = x.FirstDescription,
                SecondDescription = x.SecondDescription
            }).SingleOrDefaultAsync();
        return dto == null ? Result<ProcessStepDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<ProcessStepDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<ProcessStepComboDto>>> IQueryHandlerAsync<Result<List<ProcessStepComboDto>>>.Handle() =>
        Result<List<ProcessStepComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new ProcessStepComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.FirstDescription ?? x.Id.ToString()
            }).ToListAsync());
}
