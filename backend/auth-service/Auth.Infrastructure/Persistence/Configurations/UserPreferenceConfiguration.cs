using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class UserPreferenceConfiguration : IEntityTypeConfiguration<UserPreference>
    {
        public void Configure(EntityTypeBuilder<UserPreference> builder)
        {
            builder.ToTable("user_preferences");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)").ValueGeneratedOnAdd();
            builder.Property(x => x.User_id).HasColumnName("user_id").HasColumnType("char(36)");
            builder.Property(x => x.Theme).HasColumnName("theme").HasColumnType("varchar(50)");
            builder.Property(x => x.Accent).HasColumnName("accent").HasColumnType("varchar(50)");
            builder.Property(x => x.Ajuste).HasColumnName("ajuste").HasColumnType("varchar(100)");
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.UtcNow).ValueGeneratedNever();
            builder.Property(x => x.Updated_at).HasColumnName("updated_at").HasColumnType("timestamp").HasDefaultValue(DateTime.UtcNow).ValueGeneratedNever();
            builder.HasIndex(x => x.User_id).IsUnique();
        }
    }
}
