namespace Auth.Application.Dtos.Auth
{
    public class RegisterStep1ResponseDto
    {
        public required Guid RegistrationId { get; set; }
        public required int CurrentStep { get; set; }
        public required string Message { get; set; }
    }
}
