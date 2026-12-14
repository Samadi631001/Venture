using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureMerge;
public record EditVentureMergeDto(
    Guid Guid,
    long Revision,
    [Required] int? VentureFkey,
    int? Fkey,
    [MaxLength(10)] string? CreationDate,
    int? LastFlwProcBoxFkey) : ICommand;
