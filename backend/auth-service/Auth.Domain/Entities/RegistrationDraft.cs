using Auth.Domain.Common;

namespace Auth.Domain.Entities
{
    public class RegistrationDraft
        (
            Guid id,
            Guid user_id,
            int currentStep,
            bool completed,
            DateTime created_at,
            DateTime updated_at
        ) : BaseEntity<Guid>(id)
    {
        public Guid User_id { get; set; } = user_id;
        public int CurrentStep { get; set; } = currentStep;
        public bool Completed { get; set; } = completed;
        public DateTime Created_at { get; set; } = created_at;
        public DateTime Updated_at { get; set; } = updated_at;

        public void Touch()
        {
            Updated_at = DateTime.UtcNow;
        }
    }
}
