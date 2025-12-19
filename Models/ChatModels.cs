namespace RagChatApi.Models
{
    public class ChatSessionDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "New Chat";
        public DateTime CreatedAt { get; set; }
    }

    public class ChatMessageDto
    {
        public long Id { get; set; }
        public Guid ChatId { get; set; }
        public string Role { get; set; } = "user"; // user|assistant
        public string Content { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }



}
