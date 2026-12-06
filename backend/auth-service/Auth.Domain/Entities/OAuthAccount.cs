using Auth.Domain.Common;

namespace Auth.Domain.Entities
{
    public class OAuthAccount
        (
            Guid id,
            Guid user_id,
            string provider,
            string provider_user_id,
            string provider_email,
            DateTime created_at,
            DateTime updated_at
        ) : BaseEntity<Guid>(id)
    {
        public Guid User_id { get; set; } = user_id;
        public string Provider { get; set; } = provider;
        public string Provider_user_id { get; set; } = provider_user_id;
        public string Provider_email { get; set; } = provider_email;
        public DateTime Created_at { get; set; } = created_at;
        public DateTime Updated_at { get; set; } = updated_at;
    }
}
