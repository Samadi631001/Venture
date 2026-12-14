using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskControl;
public record EditRiskControlDto(
    Guid Guid,
    long Revision,
    short? PType,
    string? Comment,
    int? TblMasterFkey,
    int? RiskAnalizeFkey,
    int? RiskMainFkey) : ICommand;
