namespace RiskManagement.Domain.FormDefinitionAgg.Service;
public interface IFormDefinitionService
{
    Task<bool> IsValidAsync(FormDefinition item);
}
