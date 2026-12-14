using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliType;
using RiskManagement.Domain.VentureControliTypeAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureControliTypeQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureControliTypeListDto>>>,
      IQueryHandlerAsync<Result<VentureControliTypeDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureControliTypeComboDto>>>
{
    private IQueryable<VentureControliType> Items => context.VentureControliTypeRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureControliTypeListDto>>> Handle() =>
        Result<List<VentureControliTypeListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControliTypeListDto(x.Id, x.Guid, x.Revision, x.VentureControliDesc)).ToListAsync());

    public async Task<Result<VentureControliTypeDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureControliTypeDetailDto(x.Id, x.Guid, x.Revision, x.VentureControliDesc)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureControliTypeDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureControliTypeDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureControliTypeComboDto>>> IQueryHandlerAsync<Result<List<VentureControliTypeComboDto>>>.Handle() =>
        Result<List<VentureControliTypeComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControliTypeComboDto(x.Id, x.Guid, x.VentureControliDesc ?? x.Id.ToString())).ToListAsync());
}
