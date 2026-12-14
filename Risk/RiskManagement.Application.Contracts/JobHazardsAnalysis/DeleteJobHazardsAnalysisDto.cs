using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.JobHazardsAnalysis;
public record DeleteJobHazardsAnalysisDto(
    Guid Guid, long Revision) : ICommand;
