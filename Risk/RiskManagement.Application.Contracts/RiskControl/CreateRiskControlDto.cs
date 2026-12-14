using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskControl;
public record CreateRiskControlDto(
    short? PType,
    string? Comment,
    int? TblMasterFkey,
    int? RiskAnalizeFkey,
    int? RiskMainFkey) : ICommand;
