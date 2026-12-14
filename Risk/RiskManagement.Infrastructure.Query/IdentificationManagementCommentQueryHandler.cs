using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationManagementComment;
using RiskManagement.Domain.IdentificationManagementCommentAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class IdentificationManagementCommentQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<IdentificationManagementCommentListDto>>>,
      IQueryHandlerAsync<Result<IdentificationManagementCommentDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<IdentificationManagementCommentComboDto>>>
{
    private IQueryable<IdentificationManagementComment> Items => context.IdentificationManagementComments.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<IdentificationManagementCommentListDto>>> Handle() =>
        Result<List<IdentificationManagementCommentListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentificationManagementCommentListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                RiskIdentificationId = x.RiskIdentificationId
            }).ToListAsync());

    public async Task<Result<IdentificationManagementCommentDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new IdentificationManagementCommentDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Description = x.Description,
                RiskIdentificationId = x.RiskIdentificationId
            }).SingleOrDefaultAsync();
        return dto == null ? Result<IdentificationManagementCommentDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<IdentificationManagementCommentDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<IdentificationManagementCommentComboDto>>> IQueryHandlerAsync<Result<List<IdentificationManagementCommentComboDto>>>.Handle() =>
        Result<List<IdentificationManagementCommentComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new IdentificationManagementCommentComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Description ?? x.Id.ToString()
            }).ToListAsync());
}
