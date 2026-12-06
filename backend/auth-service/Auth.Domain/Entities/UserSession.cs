using Auth.Domain.Common;

namespace Auth.Domain.Entities
{
    public class UserSession
        (
            Guid id,
            Guid user_id,
            Guid refresh_token_id,
            string? device_name,
            string? ip_address,
            DateTime created_at,
            DateTime last_activity_at,
            DateTime? revoked_at
        ) : BaseEntity<Guid>(id)
    {
        public Guid User_id { get; set; } = user_id;
        public Guid Refresh_token_id { get; set; } = refresh_token_id;
        public string? Device_name { get; set; } = device_name;
        public string? Ip_address { get; set; } = ip_address;
        public DateTime Created_at { get; set; } = created_at;
        public DateTime Last_activity_at { get; set; } = last_activity_at;
        public DateTime? Revoked_at { get; set; } = revoked_at;

        public void Revoke()
        {
            Revoked_at = DateTime.UtcNow;
            Last_activity_at = DateTime.UtcNow;
        }

        public void Touch()
        {
            Last_activity_at = DateTime.UtcNow;
        }
    }
}
