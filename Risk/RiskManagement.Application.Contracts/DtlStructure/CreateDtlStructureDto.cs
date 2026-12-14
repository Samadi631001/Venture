using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DtlStructure;
public record CreateDtlStructureDto(
    int? HdrStructureFkey,
    int? Radif,
    [MaxLength(20)] string? LName,
    [MaxLength(50)] string? FName,
    short? FldType,
    int? ColNo,
    int? CharCount,
    int? StartIndex) : ICommand;
