using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.WorkflowBackupAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class WorkflowBackupMapping : IEntityTypeConfiguration<WorkflowBackup>
{
    public void Configure(EntityTypeBuilder<WorkflowBackup> b)
    {
        b.ToTable("WorkFlow1", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.WorkFlowPkey).HasColumnName("WorkFlow_Pkey");
        b.Property(x => x.TblFormsFkey).HasColumnName("TblForms_Fkey");
        b.Property(x => x.TblMasterFkey).HasColumnName("TblMaster_Fkey");
        b.Property(x => x.TblDetailFkey).HasColumnName("TblDetail_Fkey");
        b.Property(x => x.FlwProcessBoxFkey).HasColumnName("FlwProcessBox_Fkey");
        b.Property(x => x.PersoneliGetId).HasColumnName("Personeli_GetId");
        b.Property(x => x.PersoneliGiveId).HasColumnName("Personeli_GiveId");
        b.Property(x => x.WorkFlowDate).HasColumnName("WorkFlow_Date").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.WorkFlowTime).HasColumnName("WorkFlow_Time").IsUnicode(false).IsFixedLength().HasMaxLength(8);
        b.Property(x => x.Comment).HasColumnName("Comment").HasMaxLength(500);
        b.Property(x => x.WorkFlowIsRead).HasColumnName("WorkFlow_IsRead");
        b.Property(x => x.WorkFlowTypeSend).HasColumnName("WorkFlow_TypeSend");
    }
}
