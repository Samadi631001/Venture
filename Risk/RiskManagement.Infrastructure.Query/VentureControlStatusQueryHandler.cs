using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlStatus;
using RiskManagement.Domain.VentureControlStatusAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureControlStatusQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureControlStatusListDto>>>,
      IQueryHandlerAsync<Result<VentureControlStatusDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureControlStatusComboDto>>>
{
    private IQueryable<VentureControlStatus> Items => context.VentureControlStatuses.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureControlStatusListDto>>> Handle() =>
        Result<List<VentureControlStatusListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControlStatusListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description
            }).ToListAsync());

    public async Task<Result<VentureControlStatusDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureControlStatusDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureControlStatusDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureControlStatusDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureControlStatusComboDto>>> IQueryHandlerAsync<Result<List<VentureControlStatusComboDto>>>.Handle() =>
        Result<List<VentureControlStatusComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControlStatusComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
