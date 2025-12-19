namespace RagChatApi.Models
{
    public class ErrorResponse
    {
        public string Message { get; set; } = "";
        public object? Details { get; set; }
    }
}
