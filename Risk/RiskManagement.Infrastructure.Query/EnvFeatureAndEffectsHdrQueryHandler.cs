using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsHdr;
using RiskManagement.Domain.EnvFeatureAndEffectsHdrAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvFeatureAndEffectsHdrQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvFeatureAndEffectsHdrListDto>>>,
      IQueryHandlerAsync<Result<EnvFeatureAndEffectsHdrDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvFeatureAndEffectsHdrComboDto>>>
{
    private IQueryable<EnvFeatureAndEffectsHdr> Items => context.EnvFeatureAndEffectsHdrRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvFeatureAndEffectsHdrListDto>>> Handle() =>
        Result<List<EnvFeatureAndEffectsHdrListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureAndEffectsHdrListDto(x.Id, x.Guid, x.Revision, x.Date, x.Year, x.ProcessLevelFkey, x.Ptype, x.TypeSend, x.FormNumber, x.UnitGuid)).ToListAsync());

    public async Task<Result<EnvFeatureAndEffectsHdrDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvFeatureAndEffectsHdrDetailDto(x.Id, x.Guid, x.Revision, x.Date, x.Year, x.ProcessLevelFkey, x.Ptype, x.TypeSend, x.FormNumber, x.UnitGuid)).SingleOrDefaultAsync();
        return dto == null ? Result<EnvFeatureAndEffectsHdrDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvFeatureAndEffectsHdrDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvFeatureAndEffectsHdrComboDto>>> IQueryHandlerAsync<Result<List<EnvFeatureAndEffectsHdrComboDto>>>.Handle() =>
        Result<List<EnvFeatureAndEffectsHdrComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvFeatureAndEffectsHdrComboDto(x.Id, x.Guid, x.Id.ToString())).ToListAsync());
}
