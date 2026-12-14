using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureRelation;

public class EditVentureRelationDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    [Required, MaxLength(50)]
    public string? RelationName { get; set; }
    public Guid? UnitGuid { get; set; }
}
