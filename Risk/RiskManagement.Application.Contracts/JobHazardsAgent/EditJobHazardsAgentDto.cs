using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardsAgent;
public record EditJobHazardsAgentDto(
    Guid Guid,
    long Revision,
    [Required, MaxLength(1000)] string? Title,
    [Required] int? JobHazardsHdrId,
    short? Model,
    [MaxLength(10)] string? CreationDate) : ICommand;
