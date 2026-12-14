using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ControlHeader;
public record EditControlHeaderDto(
    Guid Guid,
    long Revision,
    [MaxLength(10)] string? Date,
    int? ProjectFkey,
    int? FlwProcessBoxFkey,
    int? ProcessDorehHdrFkey,
    int? Number,
    [Required] int? RiskDtlFkey,
    int? RiskHdrFkey) : ICommand;
