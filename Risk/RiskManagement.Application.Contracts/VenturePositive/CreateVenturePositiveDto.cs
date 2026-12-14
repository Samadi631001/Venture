using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VenturePositive;
public record CreateVenturePositiveDto(
    [Required] int? VentureFkey,
    [MaxLength(1000)] string? Desc,
    short? VenturePtype,
    [MaxLength(10)] string? CreationDate,
    int? PositiveRiskTypeInsideId) : ICommand;
