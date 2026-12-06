namespace Auth.Domain.Enums
{
    public enum Roles
    {
        ADMIN = 1,
        USER = 2,
        MODERATOR = 3
    }

    public static class RoleNames
    {
        public static string FromId(int roleId) =>
            Enum.IsDefined(typeof(Roles), roleId)
                ? ((Roles)roleId).ToString()
                : throw new ArgumentOutOfRangeException(nameof(roleId), "El usuario no tiene un rol válido.");
    }
}
