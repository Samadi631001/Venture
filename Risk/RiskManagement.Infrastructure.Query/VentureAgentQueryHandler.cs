using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<VentureAgent> Items => context.VentureAgents.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureAgentListDto>>> Handle() =>
        Result<List<VentureAgentListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAgentListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                VentureId = x.VentureId,
                AgentRiskTypeInsideId = x.AgentRiskTypeInsideId
            }).ToListAsync());

    public async Task<Result<VentureAgentDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureAgentDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                VentureId = x.VentureId,
                AgentRiskTypeInsideId = x.AgentRiskTypeInsideId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureAgentDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureAgentDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureAgentComboDto>>> IQueryHandlerAsync<Result<List<VentureAgentComboDto>>>.Handle() =>
        Result<List<VentureAgentComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureAgentComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
