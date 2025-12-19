namespace RagChatApi.Models
{

    public class UploadResponse
    {
        public Guid DocumentId { get; set; }
        public Guid ScopeChatId { get; set; } // which chat this doc belongs to
        public string FileName { get; set; } = "";
        public int ChunkCount { get; set; }
    }

    public class AskRequest
    {
        public string? GuestId { get; set; }

        public Guid? ChatId { get; set; }

        public string Question { get; set; } = "";
    }

    public class AskResponse
    {
        public string Answer { get; set; } = "";
        public int UsedChunks { get; set; }
        public int? GuestRemainingMessages { get; set; }
    }

    public class MigrateGuestRequest
    {
        public string GuestId { get; set; } = "";
    }

}
