using Auth.Domain.Entities;
using Auth.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class UsersConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Email).HasColumnName("email").HasColumnType("varchar(150)");
            builder.Property(x => x.DisplayName).HasColumnName("displayName").HasColumnType("varchar(100)");
            builder.Property(x => x.Password).HasColumnName("password").HasColumnType("varchar(150)");
            builder.Property(x => x.AvatarUrl).HasColumnName("AvatarUrl").HasDefaultValue("").ValueGeneratedNever();
            builder.Property(x => x.Role).HasColumnName("role").HasColumnType("enum('JOYENT', 'CRITIC', 'ADMIN')").HasDefaultValue(Role.JOYENT).ValueGeneratedNever();
            builder.Property(x => x.Status).HasColumnName("status").HasColumnType("enum('ACTIVE', 'INACTIVE', 'BLOCKED')").HasDefaultValue(Status.ACTIVE).ValueGeneratedNever();
            builder.Property(x => x.EmailConfirmed).HasColumnName("email_confirmed").HasDefaultValue(true).ValueGeneratedNever();
            builder.Property(x => x.Tel).HasColumnName("tel").HasColumnType("text");
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
            builder.Property(x => x.Updated_at).HasColumnName("updated_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
        }
    }
}
