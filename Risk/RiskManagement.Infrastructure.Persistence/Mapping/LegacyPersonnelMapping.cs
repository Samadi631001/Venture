using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.LegacyPersonnelAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class LegacyPersonnelMapping : IEntityTypeConfiguration<LegacyPersonnel>
{
    public void Configure(EntityTypeBuilder<LegacyPersonnel> b)
    {
        b.ToTable("Tbl_Personel", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("PK_ID").ValueGeneratedOnAdd();
        b.Property(x => x.PersonelNo).HasColumnName("PersonelNo");
        b.Property(x => x.Fname).HasColumnName("Fname").HasMaxLength(25);
        b.Property(x => x.Lname).HasColumnName("Lname").HasMaxLength(50);
        b.Property(x => x.FatherName).HasColumnName("FatherName").HasMaxLength(25);
        b.Property(x => x.BirthDate).HasColumnName("BirthDate").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.MeliCode).HasColumnName("MeliCode").IsUnicode(false).IsFixedLength().HasMaxLength(10);
        b.Property(x => x.FKPEmployKind).HasColumnName("FK_P_EmployKind");
        b.Property(x => x.FKCompanyID).HasColumnName("FK_CompanyID");
        b.Property(x => x.FKOfficeID).HasColumnName("FK_OfficeID");
        b.Property(x => x.FKMadrakType).HasColumnName("FK_MadrakType");
        b.Property(x => x.Active).HasColumnName("Active");
        b.Property(x => x.Vahed).HasColumnName("Vahed");
        b.Property(x => x.FKPostID).HasColumnName("FK_PostID");
        b.Property(x => x.Tel1).HasColumnName("Tel1").IsUnicode(false).HasMaxLength(10);
        b.Property(x => x.Tel2).HasColumnName("Tel2").IsUnicode(false).HasMaxLength(15);
        b.Property(x => x.AdressOther).HasColumnName("Adress_other").HasMaxLength(100);
        b.Property(x => x.FKGroup).HasColumnName("FK_Group");
    }
}
