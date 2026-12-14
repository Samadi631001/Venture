using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.ImportField;

public class EditImportFieldDto : ICommand
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? ImportLayoutId { get; set; }
    public int? RowNumber { get; set; }
    [MaxLength(20)]
    public string? LName { get; set; }
    [MaxLength(50)]
    public string? FName { get; set; }
    public short? FieldType { get; set; }
    public int? ColumnNumber { get; set; }
    public int? CharacterCount { get; set; }
    public int? StartIndex { get; set; }
}
