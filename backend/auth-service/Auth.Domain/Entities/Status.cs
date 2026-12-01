namespace Auth.Domain.Entities
{
    public class Status
        (
            int id,
            string name,
            string description,
            DateTime created_at
        )
    {
        public int Id { get; private set; } = id;
        public string Name { get; private set; } = name;
        public string Description { get; private set; } = description;
        public DateTime Created_at { get; private set; } = created_at;
    }
}
