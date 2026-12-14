using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Urgency;
using RiskManagement.Domain.UrgencyAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class UrgencyQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<UrgencyListDto>>>,
      IQueryHandlerAsync<Result<UrgencyDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<UrgencyComboDto>>>
{
    private IQueryable<Urgency> Items => context.Urgencies.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<UrgencyListDto>>> Handle() =>
        Result<List<UrgencyListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new UrgencyListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                UrgencyDescription = x.UrgencyDescription,
                UrgencyNumber = x.UrgencyNumber,
                VentureType = x.VentureType
            }).ToListAsync());

    public async Task<Result<UrgencyDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new UrgencyDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                UrgencyDescription = x.UrgencyDescription,
                UrgencyNumber = x.UrgencyNumber,
                VentureType = x.VentureType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<UrgencyDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<UrgencyDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<UrgencyComboDto>>> IQueryHandlerAsync<Result<List<UrgencyComboDto>>>.Handle() =>
        Result<List<UrgencyComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new UrgencyComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.UrgencyDescription ?? x.Id.ToString()
            }).ToListAsync());
}
