using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvFeatureAndEffectsHdr;
public record EditEnvFeatureAndEffectsHdrDto(
    Guid Guid,
    long Revision,
    [MaxLength(10)] string? Date,
    int? Year,
    int? ProcessLevelFkey,
    short Ptype,
    short? TypeSend,
    [MaxLength(10)] string? FormNumber,
    Guid? UnitGuid) : ICommand;
