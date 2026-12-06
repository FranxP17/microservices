using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("refresh_tokens");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.User_id).HasColumnName("user_id").HasColumnType("char(36)");
            builder.Property(x => x.Token_hash).HasColumnName("token_hash").HasColumnType("varchar(200)");
            builder.HasIndex(x => x.Token_hash).IsUnique();
            builder.HasIndex(x => x.User_id);
            builder.Property(x => x.Expires_at).HasColumnName("expires_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
            builder.Property(x => x.Revoked_at).HasColumnName("revoked_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
        }
    }
}
