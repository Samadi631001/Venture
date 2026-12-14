using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateFeature;
public record CreateEnvTemplateFeatureDto(
    int? TableFkey,
    int? EnvTemplateActivityFkey,
    byte? PType) : ICommand;
