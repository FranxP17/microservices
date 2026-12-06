using Auth.Domain.Common;

namespace Auth.Domain.Entities
{
    public class RevokedToken(
            Guid id, 
            Guid jti,
            Guid userId,
            DateTime revoked_at,
            DateTime expires_at
        ) : BaseEntity<Guid>(id)
    {
        public Guid Jti { get; set; } = jti;
        public Guid UserId { get; set; } = userId;
        public DateTime Revoked_at { get; set; } = revoked_at;
        public DateTime Expires_at { get; set; } = expires_at;
    }
}
