using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.TblDelegatePersonAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class TblDelegatePersonMapping : IEntityTypeConfiguration<TblDelegatePerson>
{
    public void Configure(EntityTypeBuilder<TblDelegatePerson> b)
    {
        b.ToTable("TblDelegatePerson", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("TblDelegatePerson_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PType).HasColumnName("TblDelegatePerson_pType");
        b.Property(x => x.StartDate).HasColumnName("TblDelegatePerson_StartDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.EndDate).HasColumnName("TblDelegatePerson_EndDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.DelegatePersonelID).HasColumnName("DelegatePersonelID");
        b.Property(x => x.CurrentPersonelID).HasColumnName("CurrentPersonelID");
    }
}
