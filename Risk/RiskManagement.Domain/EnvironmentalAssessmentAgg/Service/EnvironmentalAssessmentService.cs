namespace RiskManagement.Domain.EnvironmentalAssessmentAgg.Service;

public class EnvironmentalAssessmentService(IUserManagement users) : IEnvironmentalAssessmentService
{
    public async Task<bool> IsValidAsync(EnvironmentalAssessment item)
    {
        if (item.Date?.Length > 10) return false;
        if (item.FormNumber?.Length > 10) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        return true;
    }
}
