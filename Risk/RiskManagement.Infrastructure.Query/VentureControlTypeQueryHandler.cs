using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlType;
using RiskManagement.Domain.VentureControlTypeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureControlTypeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureControlTypeListDto>>>,
      IQueryHandlerAsync<Result<VentureControlTypeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureControlTypeComboDto>>>
{
    private IQueryable<VentureControlType> Items => context.VentureControlTypes.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureControlTypeListDto>>> Handle() =>
        Result<List<VentureControlTypeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControlTypeListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ControlDescription = x.ControlDescription
            }).ToListAsync());

    public async Task<Result<VentureControlTypeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureControlTypeDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ControlDescription = x.ControlDescription
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureControlTypeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureControlTypeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureControlTypeComboDto>>> IQueryHandlerAsync<Result<List<VentureControlTypeComboDto>>>.Handle() =>
        Result<List<VentureControlTypeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControlTypeComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.ControlDescription ?? x.Id.ToString()
            }).ToListAsync());
}
