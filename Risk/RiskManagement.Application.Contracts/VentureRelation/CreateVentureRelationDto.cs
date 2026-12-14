using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureRelation;

public class CreateVentureRelationDto : ICommand
{
    [Required, MaxLength(50)]
    public string? RelationName { get; set; }
    public Guid? UnitGuid { get; set; }
}
