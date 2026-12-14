using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ParameterFeatureEffects;
public record DeleteParameterFeatureEffectsDto(
    Guid Guid, long Revision) : ICommand;
