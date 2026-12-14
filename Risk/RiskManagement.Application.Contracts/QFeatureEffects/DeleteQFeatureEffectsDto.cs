using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.QFeatureEffects;
public record DeleteQFeatureEffectsDto(
    Guid Guid, long Revision) : ICommand;
