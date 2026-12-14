using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardsAgent;
public record DeleteJobHazardsAgentDto(
    Guid Guid, long Revision) : ICommand;
