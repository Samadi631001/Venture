using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalMeasurement;
using RiskManagement.Domain.EnvironmentalMeasurementAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalMeasurementQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalMeasurementListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalMeasurementDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalMeasurementComboDto>>>
{
    private IQueryable<EnvironmentalMeasurement> Items => context.EnvironmentalMeasurements.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalMeasurementListDto>>> Handle() =>
        Result<List<EnvironmentalMeasurementListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalMeasurementListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                EnvironmentalParameterId = x.EnvironmentalParameterId,
                ParameterQtyFeatureEffectsId = x.ParameterQtyFeatureEffectsId,
                EnvironmentalAssessmentDetailId = x.EnvironmentalAssessmentDetailId,
                Amount = x.Amount,
                EnvironmentalParameterGuid = x.EnvironmentalParameterGuid
            }).ToListAsync());

    public async Task<Result<EnvironmentalMeasurementDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalMeasurementDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                EnvironmentalParameterId = x.EnvironmentalParameterId,
                ParameterQtyFeatureEffectsId = x.ParameterQtyFeatureEffectsId,
                EnvironmentalAssessmentDetailId = x.EnvironmentalAssessmentDetailId,
                Amount = x.Amount,
                EnvironmentalParameterGuid = x.EnvironmentalParameterGuid
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalMeasurementDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalMeasurementDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalMeasurementComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalMeasurementComboDto>>>.Handle() =>
        Result<List<EnvironmentalMeasurementComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalMeasurementComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Id.ToString()
            }).ToListAsync());
}
