using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.RiskRecord;

public class DeleteRiskRecordDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
