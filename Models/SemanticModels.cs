namespace RagChatApi.Models
{
    public enum BlockType
    {
        Paragraph,
        TableRow,
        JsonObject,
        JsonArray,
        KeyValue
    }
    public class SemanticBlock
    {
        public BlockType Type { get; set; }
        public string Content { get; set; } = "";
        public string? Path { get; set; } // JSONPath / CSV headers etc.
    }
}
