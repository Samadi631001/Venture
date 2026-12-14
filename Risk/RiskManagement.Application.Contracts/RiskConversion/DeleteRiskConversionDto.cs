using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskConversion;

public class DeleteRiskConversionDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
