using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;

public class DeleteEnvironmentalTemplateAspectDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
