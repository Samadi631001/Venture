using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalAspectDefault;

public class DeleteEnvironmentalAspectDefaultDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
