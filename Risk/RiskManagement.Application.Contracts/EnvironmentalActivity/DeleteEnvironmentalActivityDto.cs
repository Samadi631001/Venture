using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.EnvironmentalActivity;

public class DeleteEnvironmentalActivityDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
