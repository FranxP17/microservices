namespace Auth.Domain.Common;

public abstract class BaseEntity<TId>(TId id)
{
    public TId Id { get; protected set; } = id;
}
