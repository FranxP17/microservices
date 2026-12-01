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
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)").ValueGeneratedOnAdd();
            builder.Property(x => x.Jti).HasColumnName("jti").HasColumnType("char(36)");
            builder.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("char(36)");
            builder.Property(x => x.Revoked_at).HasColumnName("revoked_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
            builder.Property(x => x.Expires_at).HasColumnName("expires_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now.AddDays(7)).ValueGeneratedNever();
        }
    }
}
