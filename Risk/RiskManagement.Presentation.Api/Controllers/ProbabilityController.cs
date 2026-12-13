using Microsoft.AspNetCore.Mvc;
namespace RiskManagement;
[ApiController, Route("api/[controller]")]
public class ProbabilityController(ActingIdentityResolver resolver,
    IProbabilityQueryFacade query, IProbabilityCommandFacade command) : PositionControllerBase(resolver)
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) =>
        await Check(ProbabilityPermissions.Read, ct) is Guid p ? Ok(await query.List(p,ct)) : Forbid();

    [HttpPost]
    public async Task<IActionResult> Save(Probability item,CancellationToken ct)
    {
        if (await Check(ProbabilityPermissions.Write,ct) is not Guid p) return Forbid();
        try { return await command.Save(p,item,ct) is int id ? Ok(id) : Conflict(); }
        catch (ArgumentException) { return BadRequest(); }
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id,[FromQuery] long revision,CancellationToken ct)
    {
        if (await Check(ProbabilityPermissions.Delete,ct) is not Guid p) return Forbid();
        if (revision < 1) return BadRequest();
        return await command.Delete(p,id,revision,ct) ? NoContent() : Conflict();
    }
}
