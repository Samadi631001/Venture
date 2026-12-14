using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.DtlStructure;
public record DeleteDtlStructureDto(
    Guid Guid, long Revision) : ICommand;
