using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.HazardType;

public class DeleteHazardTypeDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
}
