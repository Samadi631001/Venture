using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskHeader;
public record EditRiskHeaderDto(
    Guid Guid,
    long Revision,
    [MaxLength(10)] string? Date,
    int? No,
    int? FlwProcessBoxFkey,
    int? ProcessDorehHdrFkey,
    int? RiskFormsFkey,
    int? FormHdrOuterFkey,
    [Required] Guid? UnitGuid) : ICommand;
