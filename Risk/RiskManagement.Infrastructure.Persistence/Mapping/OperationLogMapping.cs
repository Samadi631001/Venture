using Epc.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public class OperationLogMapping:IEntityTypeConfiguration<OperationLog>
{
    public void Configure(EntityTypeBuilder<OperationLog> builder)
    {
        builder.HasKey(c => c.Guid);
    }
}
