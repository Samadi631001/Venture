using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeatureAndEffectsHdr;
public record DeleteEnvFeatureAndEffectsHdrDto(
    Guid Guid, long Revision) : ICommand;
