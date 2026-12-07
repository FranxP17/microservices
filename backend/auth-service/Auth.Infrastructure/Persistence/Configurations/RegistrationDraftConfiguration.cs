using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Infrastructure.Persistence.Configurations
{
    public class RegistrationDraftConfiguration : IEntityTypeConfiguration<RegistrationDraft>
    {
        public void Configure(EntityTypeBuilder<RegistrationDraft> builder)
        {
            builder.ToTable("registration_drafts");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).HasColumnName("id").HasColumnType("char(36)").ValueGeneratedOnAdd();
            builder.Property(x => x.User_id).HasColumnName("user_id").HasColumnType("char(36)");
            builder.Property(x => x.CurrentStep).HasColumnName("current_step").HasColumnType("int").HasDefaultValue(1).ValueGeneratedNever();
            builder.Property(x => x.Completed).HasColumnName("completed").HasDefaultValue(false).ValueGeneratedNever();
            builder.Property(x => x.Created_at).HasColumnName("created_at").HasColumnType("timestamp").HasDefaultValue(DateTime.UtcNow).ValueGeneratedNever();
            builder.Property(x => x.Updated_at).HasColumnName("updated_at").HasColumnType("timestamp").HasDefaultValue(DateTime.UtcNow).ValueGeneratedNever();
            builder.HasIndex(x => x.User_id).IsUnique();
        }
    }
}
