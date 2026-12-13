using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.PersonelJobAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class PersonelJobMapping : IEntityTypeConfiguration<PersonelJob>
{
    public void Configure(EntityTypeBuilder<PersonelJob> b)
    {
        b.ToTable("PersonelJob", "archive");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("PersonelJob_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.PersonelFkey).HasColumnName("Personel_Fkey");
        b.Property(x => x.JobsFkey).HasColumnName("Jobs_Fkey");
    }
}
