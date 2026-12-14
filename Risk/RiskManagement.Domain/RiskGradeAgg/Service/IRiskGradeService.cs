namespace RiskManagement.Domain.RiskGradeAgg.Service;
public interface IRiskGradeService
{
    Task<bool> IsValidAsync(RiskGrade item, int exceptId = 0);
}
