using Auth.Domain.Common;

namespace Auth.Domain.Entities
{
    public class RefreshToken
        (
            Guid id,
            Guid user_id,
            string token_hash,
            DateTime expires_at,
            DateTime revoked_at,
            DateTime created_at
        ) : BaseEntity<Guid>(id)
    {
        public Guid User_id { get; set; } = user_id;
        public string Token_hash { get; set; } = token_hash;
        public DateTime Expires_at { get; set; } = expires_at;
        public DateTime Revoked_at { get; set; } = revoked_at;
        public DateTime Created_at { get; set; } = created_at;
    }
}
