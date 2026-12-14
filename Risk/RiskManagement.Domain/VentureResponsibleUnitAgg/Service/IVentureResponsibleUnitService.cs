namespace RiskManagement.Domain.VentureResponsibleUnitAgg.Service;
public interface IVentureResponsibleUnitService
{
    Task<bool> IsValidAsync(VentureResponsibleUnit item, int exceptId = 0);
}
