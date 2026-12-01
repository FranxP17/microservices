using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class OAuthAccountConfiguration : IEntityTypeConfiguration<OAuthAccount>
    {
        public void Configure(EntityTypeBuilder<OAuthAccount> builder)
        {
            builder.ToTable("oauth_accounts");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").HasColumnType("uuid").ValueGeneratedOnAdd();
            builder.Property(x => x.User_id).HasColumnName("user_id").HasColumnType("uuid");
            builder.Property(x => x.Provider).HasColumnName("provider").HasColumnType("varchar(50)");
            builder.Property(x => x.Provider_user_id).HasColumnName("provider_user_id").HasColumnType("varchar(255)");
            builder.Property(x => x.Provider_email).HasColumnName("provider_email").HasColumnType("varchar(255)");
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
            builder.Property(x => x.Updated_at).HasColumnName("updated_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
        }
    }
}
