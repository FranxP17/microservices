namespace Auth.Domain.Entities
{
    public class UserSession
        (
            int id,
            int user_id,
            int refresh_token_id,
            string device_name,
            string ip_address,
            DateTime created_at,
            DateTime last_activity_at,
            DateTime revoked_at
        )
    {
        public int Id { get; set; } = id;
        public int User_id { get; set; } = user_id;
        public int Refresh_token_id { get; set; } = refresh_token_id;
        public string Device_name { get; set; } = device_name;
        public string Ip_address { get; set; } = ip_address;
        public DateTime Created_at { get; set; } = created_at;
        public DateTime Last_activity_at { get; set; } = last_activity_at;
        public DateTime Revoked_at { get; set; } = revoked_at;
    }
}
