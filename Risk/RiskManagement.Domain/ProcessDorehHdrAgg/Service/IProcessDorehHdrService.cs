namespace RiskManagement.Domain.ProcessDorehHdrAgg.Service;
public interface IProcessDorehHdrService
{
    Task<bool> IsValidAsync(ProcessDorehHdr item);
}
