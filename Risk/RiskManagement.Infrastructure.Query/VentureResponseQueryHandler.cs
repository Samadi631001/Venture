using RiskManagement.Infrastructure.Persistence;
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
    private IQueryable<VentureResponse> Items => context.VentureResponses.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<VentureResponseListDto>>> Handle() =>
        Result<List<VentureResponseListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponseListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ResponseDescription = x.ResponseDescription,
                ResponseType = x.ResponseType
            }).ToListAsync());

    public async Task<Result<VentureResponseDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new VentureResponseDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                ResponseDescription = x.ResponseDescription,
                ResponseType = x.ResponseType
            }).SingleOrDefaultAsync();
        return dto == null ? Result<VentureResponseDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<VentureResponseDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<VentureResponseComboDto>>> IQueryHandlerAsync<Result<List<VentureResponseComboDto>>>.Handle() =>
        Result<List<VentureResponseComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new VentureResponseComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.ResponseDescription ?? x.Id.ToString()
            }).ToListAsync());
}
