using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.TblDelegatePersonLogAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class TblDelegatePersonLogMapping : IEntityTypeConfiguration<TblDelegatePersonLog>
{
    public void Configure(EntityTypeBuilder<TblDelegatePersonLog> b)
    {
        b.ToTable("TblDelegatePersonLog", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("TblDelegatePersonLog_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.TblDelegatePersonFkey).HasColumnName("TblDelegatePerson_Fkey");
        b.Property(x => x.TblDelegatePersonStartDate).HasColumnName("TblDelegatePerson_StartDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.TblDelegatePersonEndDate).HasColumnName("TblDelegatePerson_EndDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.DelegatePersonelID).HasColumnName("DelegatePersonelID");
        b.Property(x => x.CurrentPersonelID).HasColumnName("CurrentPersonelID");
        b.Property(x => x.ChangeDate).HasColumnName("ChangeDate").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.ActionChange).HasColumnName("ActionChange");
        b.Property(x => x.PersoneliNo).HasColumnName("Personeli_No");
    }
}
