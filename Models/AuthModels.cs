namespace RagChatApi.Models
{
    public class GoogleLoginRequest
    {
        public string IdToken { get; set; } = "";
    }

    public class GoogleLoginResponse
    {
        public string Token { get; set; } = "";
        public Guid UserId { get; set; }
        public string Email { get; set; } = "";
        public string Name { get; set; } = "";
        public string PictureUrl { get; set; } = "";
    }
}
