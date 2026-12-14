using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.VentureColumnName;
public record DeleteVentureColumnNameDto(
    Guid Guid, long Revision) : ICommand;
