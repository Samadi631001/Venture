using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;

public class DeleteEnvironmentalTemplateUnitDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
