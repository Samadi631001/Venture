using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardsHeader;
public record DeleteJobHazardsHeaderDto(
    Guid Guid, long Revision) : ICommand;
