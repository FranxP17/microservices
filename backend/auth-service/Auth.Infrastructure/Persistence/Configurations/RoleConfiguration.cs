using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("roles");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasColumnName("name").HasColumnType("varchar(50)");
            builder.Property(x => x.Description).HasColumnName("description").HasColumnType("varchar(150)");
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.Now).ValueGeneratedNever();
        }
    }
}
