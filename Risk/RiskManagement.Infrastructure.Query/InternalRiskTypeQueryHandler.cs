using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.InternalRiskType;
using RiskManagement.Domain.InternalRiskTypeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class InternalRiskTypeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<InternalRiskTypeListDto>>>,
      IQueryHandlerAsync<Result<InternalRiskTypeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<InternalRiskTypeComboDto>>>
{
    private IQueryable<InternalRiskType> Items => context.InternalRiskTypes.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<InternalRiskTypeListDto>>> Handle() =>
        Result<List<InternalRiskTypeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new InternalRiskTypeListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Type = x.Type,
                RiskGroupName = x.RiskGroupName,
                Comment1 = x.Comment1,
                Comment2 = x.Comment2
            }).ToListAsync());

    public async Task<Result<InternalRiskTypeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new InternalRiskTypeDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                Type = x.Type,
                RiskGroupName = x.RiskGroupName,
                Comment1 = x.Comment1,
                Comment2 = x.Comment2
            }).SingleOrDefaultAsync();
        return dto == null ? Result<InternalRiskTypeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<InternalRiskTypeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<InternalRiskTypeComboDto>>> IQueryHandlerAsync<Result<List<InternalRiskTypeComboDto>>>.Handle() =>
        Result<List<InternalRiskTypeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new InternalRiskTypeComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
