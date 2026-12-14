using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DtlStructure;
public record EditDtlStructureDto(
    Guid Guid,
    long Revision,
    int? HdrStructureFkey,
    int? Radif,
    [MaxLength(20)] string? LName,
    [MaxLength(50)] string? FName,
    short? FldType,
    int? ColNo,
    int? CharCount,
    int? StartIndex) : ICommand;
