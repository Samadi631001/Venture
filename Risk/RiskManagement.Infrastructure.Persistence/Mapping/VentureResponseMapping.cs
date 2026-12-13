using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RiskManagement.Domain.VentureResponseAgg;

namespace RiskManagement.Infrastructure.Persistence.Mapping;

public sealed class VentureResponseMapping : IEntityTypeConfiguration<VentureResponse>
{
    public void Configure(EntityTypeBuilder<VentureResponse> b)
    {
        b.ToTable("VentureResponse");
        b.HasKey(x => x.Id);
        b.Property(x => x.Id).HasColumnName("VentureResponse_Pkey").ValueGeneratedOnAdd();
        b.Property(x => x.ResponseDesc).HasColumnName("ResponseDesc").HasMaxLength(50);
        b.Property(x => x.ResponseType).HasColumnName("Response_Type");
        b.Property(x => x.PositionGuid).IsConcurrencyToken();
        b.Property(x => x.Revision).IsConcurrencyToken();
        b.HasIndex(x => x.Guid).IsUnique();
        b.HasIndex(x => new { x.PositionGuid, x.LegacyId }).IsUnique();
    }
}
