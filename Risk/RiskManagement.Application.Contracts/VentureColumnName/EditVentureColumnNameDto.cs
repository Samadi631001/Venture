using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureColumnName;
public record EditVentureColumnNameDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(100)] string? Title,
    int? TblFormsId) : ICommand;
