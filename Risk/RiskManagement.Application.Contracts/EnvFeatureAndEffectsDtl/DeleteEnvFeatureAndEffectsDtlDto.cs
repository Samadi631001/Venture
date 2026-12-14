using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeatureAndEffectsDtl;
public record DeleteEnvFeatureAndEffectsDtlDto(
    Guid Guid, long Revision) : ICommand;
