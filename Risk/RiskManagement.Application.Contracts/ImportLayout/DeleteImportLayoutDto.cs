using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ImportLayout;

public class DeleteImportLayoutDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
