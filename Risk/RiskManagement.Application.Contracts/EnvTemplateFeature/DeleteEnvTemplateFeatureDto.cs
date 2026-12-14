using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvTemplateFeature;
public record DeleteEnvTemplateFeatureDto(
    Guid Guid, long Revision) : ICommand;
