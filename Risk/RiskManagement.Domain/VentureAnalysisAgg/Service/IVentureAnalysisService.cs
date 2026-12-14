namespace RiskManagement.Domain.VentureAnalysisAgg.Service;
public interface IVentureAnalysisService
{
    Task<bool> IsValidAsync(VentureAnalysis item);
}
