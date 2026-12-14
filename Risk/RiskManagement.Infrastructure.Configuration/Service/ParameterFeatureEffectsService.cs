using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ParameterFeatureEffectsAgg;
using RiskManagement.Domain.ParameterFeatureEffectsAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ParameterFeatureEffectsService() : IParameterFeatureEffectsService
{
    public Task<bool> IsValidAsync(ParameterFeatureEffects item)
    {
        if (item.Title?.Length > 100) return Task.FromResult(false);
        if (item.TotalCode?.Length > 50) return Task.FromResult(false);
        if (item.PollutantTitle?.Length > 200) return Task.FromResult(false);
        if (item.MeasuringUnit?.Length > 25) return Task.FromResult(false);
        if (item.AcceptableLimit?.Length > 10) return Task.FromResult(false);
        if (item.Parent == null && item.LevelNo == null && item.Code == null && item.IsLastLevel == null && string.IsNullOrWhiteSpace(item.Title) && item.Score == null && string.IsNullOrWhiteSpace(item.TotalCode) && string.IsNullOrWhiteSpace(item.PollutantTitle) && string.IsNullOrWhiteSpace(item.MeasuringUnit) && string.IsNullOrWhiteSpace(item.AcceptableLimit)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
