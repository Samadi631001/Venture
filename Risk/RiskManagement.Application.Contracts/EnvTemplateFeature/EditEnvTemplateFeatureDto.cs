using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateFeature;
public record EditEnvTemplateFeatureDto(
    Guid Guid,
    long Revision,
    int? TableFkey,
    int? EnvTemplateActivityFkey,
    byte? PType) : ICommand;
