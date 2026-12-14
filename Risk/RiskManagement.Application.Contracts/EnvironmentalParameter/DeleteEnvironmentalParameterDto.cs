using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalParameter;

public class DeleteEnvironmentalParameterDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
