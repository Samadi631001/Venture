using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalEffectLink;

public class DeleteEnvironmentalEffectLinkDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
