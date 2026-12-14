using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ImportField;

public class DeleteImportFieldDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
