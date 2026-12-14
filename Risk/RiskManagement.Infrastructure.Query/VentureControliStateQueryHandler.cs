using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliState;
using RiskManagement.Domain.VentureControliStateAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureControliStateQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureControliStateListDto>>>,
      IQueryHandlerAsync<Result<VentureControliStateDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureControliStateComboDto>>>
{
    private IQueryable<VentureControliState> Items => context.VentureControliStateRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureControliStateListDto>>> Handle() =>
        Result<List<VentureControliStateListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControliStateListDto(x.Id, x.Guid, x.Revision, x.Description)).ToListAsync());

    public async Task<Result<VentureControliStateDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureControliStateDetailDto(x.Id, x.Guid, x.Revision, x.Description)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureControliStateDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureControliStateDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureControliStateComboDto>>> IQueryHandlerAsync<Result<List<VentureControliStateComboDto>>>.Handle() =>
        Result<List<VentureControliStateComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureControliStateComboDto(x.Id, x.Guid, x.Description ?? x.Id.ToString())).ToListAsync());
}
