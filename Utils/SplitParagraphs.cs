namespace RagChatApi.Utils
{
    public static class SplitParagraph
    {
       public static IEnumerable<string> SplitParagraphs(string text)
        {
            text = (text ?? "").Replace("\r\n", "\n");
            return text
                .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p));
        }
    }
}
