using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.TblCompanyAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class TblCompanyMapping : IEntityTypeConfiguration<TblCompany>
{
    public void Configure(EntityTypeBuilder<TblCompany> b)
    {
        b.ToTable("Tbl_Company", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("PK_CompanyID").ValueGeneratedOnAdd();
        b.Property(x => x.CompanyName).HasColumnName("CompanyName").HasMaxLength(200);
        b.Property(x => x.Active).HasColumnName("Active");
    }
}
