using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.Complexity;
public record EditComplexityDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? ComplexityDesc,
    int? ComplexityNo) : ICommand;
