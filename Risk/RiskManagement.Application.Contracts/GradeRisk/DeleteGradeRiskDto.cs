using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.GradeRisk;
public record DeleteGradeRiskDto(
    Guid Guid, long Revision) : ICommand;
