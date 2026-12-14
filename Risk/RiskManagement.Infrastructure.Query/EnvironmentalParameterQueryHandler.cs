using RiskManagement.Infrastructure.Persistence;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalParameter;
using RiskManagement.Domain.EnvironmentalParameterAgg;
using Epc.Application.Query;
using Microsoft.EntityFrameworkCore;
namespace RiskManagement.Infrastructure.Query;
public class EnvironmentalParameterQueryHandler(RiskManagementQueryContext context, IPositionContext current)
    : IQueryHandlerAsync<Result<List<EnvironmentalParameterListDto>>>,
      IQueryHandlerAsync<Result<EnvironmentalParameterDetailDto>, Guid>,
      IQueryHandlerAsync<Result<List<EnvironmentalParameterComboDto>>>
{
    private IQueryable<EnvironmentalParameter> Items => context.EnvironmentalParameters.Where(x => x.PositionGuid == current.PositionGuid);
    public async Task<Result<List<EnvironmentalParameterListDto>>> Handle() =>
        Result<List<EnvironmentalParameterListDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalParameterListDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Parent = x.Parent,
                LevelNo = x.LevelNo,
                Code = x.Code,
                IsLastLevel = x.IsLastLevel,
                Title = x.Title,
                Score = x.Score,
                TotalCode = x.TotalCode,
                PollutantTitle = x.PollutantTitle,
                MeasuringUnit = x.MeasuringUnit,
                AcceptableLimit = x.AcceptableLimit
            }).ToListAsync());

    public async Task<Result<EnvironmentalParameterDetailDto>> Handle(Guid guid)
    {
        var dto = await Items.Where(x => x.Guid == guid)
            .Select(x => new EnvironmentalParameterDetailDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Revision = x.Revision,
                Parent = x.Parent,
                LevelNo = x.LevelNo,
                Code = x.Code,
                IsLastLevel = x.IsLastLevel,
                Title = x.Title,
                Score = x.Score,
                TotalCode = x.TotalCode,
                PollutantTitle = x.PollutantTitle,
                MeasuringUnit = x.MeasuringUnit,
                AcceptableLimit = x.AcceptableLimit
            }).SingleOrDefaultAsync();
        return dto == null ? Result<EnvironmentalParameterDetailDto>.Failure(null!, "رکورد یافت نشد.") : Result<EnvironmentalParameterDetailDto>.EmptyMessage(dto);
    }

    async Task<Result<List<EnvironmentalParameterComboDto>>> IQueryHandlerAsync<Result<List<EnvironmentalParameterComboDto>>>.Handle() =>
        Result<List<EnvironmentalParameterComboDto>>.EmptyMessage(await Items.OrderBy(x => x.Id)
            .Select(x => new EnvironmentalParameterComboDto
            {
                Id = x.Id,
                Guid = x.Guid,
                Title = x.Title ?? x.Id.ToString()
            }).ToListAsync());
}
