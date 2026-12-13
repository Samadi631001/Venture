using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
internal static class WriteConflict
{
    internal static bool IsExpected(DbUpdateException ex) =>
        ex is DbUpdateConcurrencyException ||
        ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 or 547 };
}
