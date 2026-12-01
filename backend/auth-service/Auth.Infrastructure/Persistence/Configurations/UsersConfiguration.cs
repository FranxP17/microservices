using Auth.Domain.Entities;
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
            builder.Property(x => x.Name).HasColumnName("name").HasColumnType("varchar(150)");
            builder.Property(x => x.Username).HasColumnName("username").HasColumnType("varchar(100)");
            builder.Property(x => x.Email).HasColumnName("email").HasColumnType("varchar(150)");
            builder.Property(x => x.Password).HasColumnName("password").HasColumnType("varchar(150)");
            builder.Property(x => x.AvatarUrl).HasColumnName("avatar_url").HasDefaultValue("").ValueGeneratedNever();
            builder.Property(x => x.Is_active).HasColumnName("is_active").HasDefaultValue(true).ValueGeneratedNever();
            builder.Property(x => x.RoleId).HasColumnName("role_id").HasColumnType("int").HasDefaultValue(2).ValueGeneratedNever();
            builder.Property(x => x.StatusId).HasColumnName("status_id").HasColumnType("int").HasDefaultValue(1).ValueGeneratedNever();
            builder.Property(x => x.EmailConfirmed).HasColumnName("email_confirmed").HasDefaultValue(true).ValueGeneratedNever();
            builder.Property(x => x.Tel).HasColumnName("tel").HasColumnType("text");
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
            builder.Property(x => x.Updated_at).HasColumnName("updated_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
        }
    }
}
