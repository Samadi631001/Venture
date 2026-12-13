using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureControliAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureControliMapping : IEntityTypeConfiguration<VentureControli>
{
    public void Configure(EntityTypeBuilder<VentureControli> b)
    {
        b.ToTable("VentureControli");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VentureControli_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.VentureFkey).HasColumnName("Venture_Fkey");
        b.Property(x => x.Desc).HasColumnName("VentureControli_Desc").HasMaxLength(200);
        b.Property(x => x.Comment).HasColumnName("Comment").HasMaxLength(2000);
        b.Property(x => x.VentureControliStateFkey).HasColumnName("VentureControliState_Fkey");
        b.Property(x => x.Number).HasColumnName("Number").HasMaxLength(20);
        b.Property(x => x.VentureControliStateDesc).HasColumnName("VentureControliStateDesc").HasMaxLength(300);
        b.Property(x => x.PersoneliFkey).HasColumnName("Personeli_Fkey");
        b.Property(x => x.CreationDate).HasColumnName("CreationDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.VentureControliTypeFkey).HasColumnName("VentureControliType_Fkey");
        b.Property(x => x.MainPursuer).HasColumnName("MainPursuer");
        b.Property(x => x.VentureRelationList).HasColumnName("VentureRelationList").IsUnicode(false).HasMaxLength(300);
        b.Property(x => x.DuplicatedFkey).HasColumnName("Duplicated_Fkey");
        b.Property(x => x.DateAction).HasColumnName("DateAction").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.TblFormsId).HasColumnName("TblFormsId");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
        b.HasOne<global::RiskManagement.Domain.VentureAgg.Venture>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.VentureControliStateAgg.VentureControliState>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureControliStateFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.VentureControliTypeAgg.VentureControliType>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.VentureControliTypeFkey })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne<global::RiskManagement.Domain.FormDefinitionAgg.FormDefinition>().WithMany()
            .HasForeignKey(x => new { x.PositionGuid, x.TblFormsId })
            .HasPrincipalKey(x => new { x.PositionGuid, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
