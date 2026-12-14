using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsHdr;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsHdr;
public interface IEnvFeatureAndEffectsHdrQueryFacade
{
    Task<Result<List<EnvFeatureAndEffectsHdrListDto>>> List();
    Task<Result<EnvFeatureAndEffectsHdrDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvFeatureAndEffectsHdrComboDto>>> GetForCombo();
}
