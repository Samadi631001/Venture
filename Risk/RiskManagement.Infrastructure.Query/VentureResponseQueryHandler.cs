using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponse;
using RiskManagement.Domain.VentureResponseAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class VentureResponseQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<VentureResponseListDto>>>,
      IQueryHandlerAsync<Result<VentureResponseDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<VentureResponseComboDto>>>
{
    private IQueryable<VentureResponse> Items => context.VentureResponseRows.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureResponseListDto>>> Handle() =>
        Result<List<VentureResponseListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponseListDto(x.Id, x.Guid, x.Revision, x.ResponseDesc, x.ResponseType)).ToListAsync());

    public async Task<Result<VentureResponseDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureResponseDetailDto(x.Id, x.Guid, x.Revision, x.ResponseDesc, x.ResponseType)).SingleOrDefaultAsync();
        return dto == null ? Result<VentureResponseDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureResponseDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureResponseComboDto>>> IQueryHandlerAsync<Result<List<VentureResponseComboDto>>>.Handle() =>
        Result<List<VentureResponseComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponseComboDto(x.Id, x.Guid, x.ResponseDesc ?? x.Id.ToString())).ToListAsync());
}
