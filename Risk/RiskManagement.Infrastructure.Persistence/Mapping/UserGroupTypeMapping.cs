using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.UserGroupTypeAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class UserGroupTypeMapping : IEntityTypeConfiguration<UserGroupType>
{
    public void Configure(EntityTypeBuilder<UserGroupType> b)
    {
        b.ToTable("UserGroupType", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("UserGroupType_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("UserGroupType_Desc").HasMaxLength(100);
        b.Property(x => x.SystemId).HasColumnName("SystemId");
    }
}
