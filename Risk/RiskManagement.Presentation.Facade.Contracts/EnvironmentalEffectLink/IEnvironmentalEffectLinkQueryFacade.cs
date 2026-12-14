using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffectLink;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffectLink;
public interface IEnvironmentalEffectLinkQueryFacade
{
    Task<Result<List<EnvironmentalEffectLinkListDto>>> List();
    Task<Result<EnvironmentalEffectLinkDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvironmentalEffectLinkComboDto>>> GetForCombo();
}
