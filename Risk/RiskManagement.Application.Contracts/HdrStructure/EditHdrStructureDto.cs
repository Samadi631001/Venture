using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.HdrStructure;
public record EditHdrStructureDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(50)] string? Desc,
    [MaxLength(10)] string? Seprator,
    short? FileType) : ICommand;
