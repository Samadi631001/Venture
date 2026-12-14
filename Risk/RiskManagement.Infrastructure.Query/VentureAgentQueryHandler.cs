using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureAgent;
using RiskManagement.Domain.VentureAgentAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureAgentQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureAgentListDto>>>,
      IQueryHandlerAsync<Result<VentureAgentDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureAgentComboDto>>>
{
    private IQueryable<VentureAgent> Items => context.VentureAgentRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureAgentListDto>>> Handle() =>
        Result<List<VentureAgentListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAgentListDto(x.Id, x.Guid, x.Revision, x.Desc, x.VentureFkey, x.AgentRiskTypeInsideId)).ToListAsync());

    public async Task<Result<VentureAgentDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureAgentDetailDto(x.Id, x.Guid, x.Revision, x.Desc, x.VentureFkey, x.AgentRiskTypeInsideId)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureAgentDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureAgentDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureAgentComboDto>>> IQueryHandlerAsync<Result<List<VentureAgentComboDto>>>.Handle() =>
        Result<List<VentureAgentComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAgentComboDto(x.Id, x.Guid, x.Desc ?? x.Id.ToString())).ToListAsync());
}
