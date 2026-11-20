using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class RevokedTokenConfiguration : IEntityTypeConfiguration<RevokedToken>
    {
        public void Configure(EntityTypeBuilder<RevokedToken> builder)
        {
            builder.ToTable("revoked_tokens");
            builder.HasKey(x => x.Jti);
            builder.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("char(36)");
            builder.Property(x => x.RevokedAt).HasColumnName("revoked_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
            builder.Property(x => x.ExpiresAt).HasColumnName("expires_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now.AddDays(7)).ValueGeneratedNever();
        }
    }
}
