using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ControlDetail;

public class DeleteControlDetailDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
