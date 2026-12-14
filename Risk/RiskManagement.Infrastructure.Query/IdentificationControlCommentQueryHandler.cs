using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationControlComment;
using RiskManagement.Domain.IdentificationControlCommentAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class IdentificationControlCommentQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<IdentificationControlCommentListDto>>>,
      IQueryHandlerAsync<Result<IdentificationControlCommentDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<IdentificationControlCommentComboDto>>>
{
    private IQueryable<IdentificationControlComment> Items => context.IdentificationControlComments.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<IdentificationControlCommentListDto>>> Handle() =>
        Result<List<IdentificationControlCommentListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentificationControlCommentListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                RiskIdentificationId = x.RiskIdentificationId
            }).ToListAsync());

    public async Task<Result<IdentificationControlCommentDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new IdentificationControlCommentDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                RiskIdentificationId = x.RiskIdentificationId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<IdentificationControlCommentDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<IdentificationControlCommentDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<IdentificationControlCommentComboDto>>> IQueryHandlerAsync<Result<List<IdentificationControlCommentComboDto>>>.Handle() =>
        Result<List<IdentificationControlCommentComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentificationControlCommentComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
