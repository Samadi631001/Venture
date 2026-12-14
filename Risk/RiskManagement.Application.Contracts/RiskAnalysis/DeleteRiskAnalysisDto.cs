using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskAnalysis;
public record DeleteRiskAnalysisDto(
    Guid Guid, long Revision) : ICommand;
