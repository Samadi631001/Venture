using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureAnalysis;
public record DeleteVentureAnalysisDto(
    Guid Guid, long Revision) : ICommand;
