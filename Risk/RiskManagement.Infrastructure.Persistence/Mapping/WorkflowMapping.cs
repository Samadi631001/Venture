using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.WorkflowAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class WorkflowMapping : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> b)
    {
        b.ToTable("WorkFlow");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("WorkFlow_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.TblFormsFkey).HasColumnName("TblForms_Fkey");
        b.Property(x => x.TblMasterFkey).HasColumnName("TblMaster_Fkey");
        b.Property(x => x.TblDetailFkey).HasColumnName("TblDetail_Fkey");
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.PersoneliGetId).HasColumnName("Personeli_GetId");
        b.Property(x => x.PersoneliGiveId).HasColumnName("Personeli_GiveId");
        b.Property(x => x.Date).HasColumnName("WorkFlow_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.Time).HasColumnName("WorkFlow_Time").IsUnicode(false).IsFixedLength().HasMaxLength(8);
        b.Property(x => x.Comment).HasColumnName("Comment").HasMaxLength(500);
        b.Property(x => x.IsRead).HasColumnName("WorkFlow_IsRead");
        b.Property(x => x.TypeSend).HasColumnName("WorkFlow_TypeSend");
        b.Property(x => x.GetDate).HasColumnName("WorkFlow_GetDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.GetTime).HasColumnName("WorkFlow_GetTime").IsUnicode(false).HasMaxLength(8);
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.FormDefinitionAgg.FormDefinition>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.TblFormsFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.FlwProcessBoxAgg.FlwProcessBox>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.FlwProcessBoxFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
