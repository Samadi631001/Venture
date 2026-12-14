using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.TblConvertRisk;
public record DeleteTblConvertRiskDto(
    Guid Guid, long Revision) : ICommand;
