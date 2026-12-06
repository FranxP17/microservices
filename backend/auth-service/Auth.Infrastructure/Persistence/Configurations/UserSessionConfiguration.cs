using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
    {
        public void Configure(EntityTypeBuilder<UserSession> builder)
        {
            builder.ToTable("user_sessions");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)").ValueGeneratedOnAdd();
            builder.Property(x => x.User_id).HasColumnName("user_id").HasColumnType("char(36)");
            builder.Property(x => x.Refresh_token_id).HasColumnName("refresh_token_id").HasColumnType("char(36)");
            builder.Property(x => x.Device_name).HasColumnName("device_name").HasColumnType("varchar(100)").IsRequired(false);
            builder.Property(x => x.Ip_address).HasColumnName("ip_address").HasColumnType("varchar(50)").IsRequired(false);
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.UtcNow).ValueGeneratedNever();
            builder.Property(x => x.Last_activity_at).HasColumnName("last_activity_at").HasColumnType("timestamp").HasDefaultValue(DateTime.UtcNow).ValueGeneratedNever();
            builder.Property(x => x.Revoked_at).HasColumnName("revoked_at").HasColumnType("timestamp").IsRequired(false);
            builder.HasIndex(x => x.User_id);
            builder.HasIndex(x => x.Refresh_token_id).IsUnique();
        }
    }
}
