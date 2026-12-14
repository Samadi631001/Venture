using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.IdentificationManagementComment;

public class CreateIdentificationManagementCommentDto : ICommand
{
    [Required, MaxLength(1000)]
    public string? Description { get; set; }
    [Required]
    public int? RiskIdentificationId { get; set; }
}
