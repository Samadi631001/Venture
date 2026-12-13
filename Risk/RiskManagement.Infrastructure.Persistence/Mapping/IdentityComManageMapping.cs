using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.IdentityComManageAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class IdentityComManageMapping : IEntityTypeConfiguration<IdentityComManage>
{
    public void Configure(EntityTypeBuilder<IdentityComManage> b)
    {
        b.ToTable("IdentityComManage");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("IdentityComManage_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.Desc).HasColumnName("IdentityComManage_Desc").HasMaxLength(1000);
        b.Property(x => x.IdentityHdrFkey).HasColumnName("IdentityHdr_Fkey");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.IdentityHeaderAgg.IdentityHeader>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.IdentityHdrFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
