using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentificationManagementComment;

public class DeleteIdentificationManagementCommentDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
