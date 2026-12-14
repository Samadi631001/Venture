using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositiveFactor;
using RiskManagement.Domain.VenturePositiveFactorAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VenturePositiveFactorQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VenturePositiveFactorListDto>>>,
      IQueryHandlerAsync<Result<VenturePositiveFactorDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VenturePositiveFactorComboDto>>>
{
    private IQueryable<VenturePositiveFactor> Items => context.VenturePositiveFactors.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VenturePositiveFactorListDto>>> Handle() =>
        Result<List<VenturePositiveFactorListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VenturePositiveFactorListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureId = x.VentureId,
                Description = x.Description,
                VenturePtype = x.VenturePtype,
                CreationDate = x.CreationDate,
                PositiveRiskTypeInsideId = x.PositiveRiskTypeInsideId
            }).ToListAsync());

    public async Task<Result<VenturePositiveFactorDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VenturePositiveFactorDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                VentureId = x.VentureId,
                Description = x.Description,
                VenturePtype = x.VenturePtype,
                CreationDate = x.CreationDate,
                PositiveRiskTypeInsideId = x.PositiveRiskTypeInsideId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VenturePositiveFactorDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VenturePositiveFactorDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VenturePositiveFactorComboDto>>> IQueryHandlerAsync<Result<List<VenturePositiveFactorComboDto>>>.Handle() =>
        Result<List<VenturePositiveFactorComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VenturePositiveFactorComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
