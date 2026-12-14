using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.AffectDomain;
using RiskManagement.Domain.AffectDomainAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class AffectDomainQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<AffectDomainListDto>>>,
      IQueryHandlerAsync<Result<AffectDomainDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<AffectDomainComboDto>>>
{
    private IQueryable<AffectDomain> Items => context.AffectDomainRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<AffectDomainListDto>>> Handle() =>
        Result<List<AffectDomainListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new AffectDomainListDto(x.Id, x.Guid, x.Revision, x.Title, x.Score, x.VentureType)).ToListAsync());

    public async Task<Result<AffectDomainDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new AffectDomainDetailDto(x.Id, x.Guid, x.Revision, x.Title, x.Score, x.VentureType)).SingleOrDefaultAsync();
        return dto == null ? Result<AffectDomainDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<AffectDomainDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<AffectDomainComboDto>>> IQueryHandlerAsync<Result<List<AffectDomainComboDto>>>.Handle() =>
        Result<List<AffectDomainComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new AffectDomainComboDto(x.Id, x.Guid, x.Title ?? x.Id.ToString())).ToListAsync());
}
