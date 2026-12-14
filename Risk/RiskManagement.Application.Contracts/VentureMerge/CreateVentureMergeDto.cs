using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureMerge;
public record CreateVentureMergeDto(
    [Required] int? VentureFkey,
    int? Fkey,
    [MaxLength(10)] string? CreationDate,
    int? LastFlwProcBoxFkey) : ICommand;
