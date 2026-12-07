using Auth.Domain.Common;

namespace Auth.Domain.Entities
{
    public class UserPreference
        (
            Guid id,
            Guid user_id,
            string theme,
            string accent,
            string ajuste,
            DateTime created_at,
            DateTime updated_at
        ) : BaseEntity<Guid>(id)
    {
        public Guid User_id { get; set; } = user_id;
        public string Theme { get; set; } = theme;
        public string Accent { get; set; } = accent;
        public string Ajuste { get; set; } = ajuste;
        public DateTime Created_at { get; set; } = created_at;
        public DateTime Updated_at { get; set; } = updated_at;
    }
}
