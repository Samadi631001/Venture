using Epc.Application.Command;
using System.ComponentModel.DataAnnotations;
namespace RiskManagement.Application.Contracts.HdrStructure;
public record DeleteHdrStructureDto(
    Guid Guid, long Revision) : ICommand;
