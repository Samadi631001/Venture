using Microsoft.AspNetCore.Mvc;
namespace RiskManagement;
[ApiController, Route("api/[controller]")]
public class ConsequenceController(ActingIdentityResolver resolver,
    IConsequenceQueryFacade query, IConsequenceCommandFacade command) : PositionControllerBase(resolver)
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) =>
        await Check(ConsequencePermissions.Read, ct) is Guid p ? Ok(await query.List(p,ct)) : Forbid();

    [HttpPost]
    public async Task<IActionResult> Save(Consequence item,CancellationToken ct)
    {
        if (await Check(ConsequencePermissions.Write,ct) is not Guid p) return Forbid();
        try { return await command.Save(p,item,ct) is int id ? Ok(id) : Conflict(); }
        catch (ArgumentException) { return BadRequest(); }
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id,[FromQuery] long revision,CancellationToken ct)
    {
        if (await Check(ConsequencePermissions.Delete,ct) is not Guid p) return Forbid();
        if (revision < 1) return BadRequest();
        return await command.Delete(p,id,revision,ct) ? NoContent() : Conflict();
    }
}
