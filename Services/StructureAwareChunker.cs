using RagChatApi.Models;
using System.Text;

namespace RagChatApi.Services
{
    public interface IStructureChunker
    {
        List<string> Chunk(List<SemanticBlock> blocks, int maxChunkChars);
    }
    public class StructureAwareChunker:IStructureChunker
    {
        public List<string> Chunk(List<SemanticBlock> blocks, int maxChunkChars)
        {
            var chunks = new List<string>();
            var sb = new StringBuilder();

            foreach (var b in blocks)
            {
                // Include type + path for stronger grounding
                var prefix = b.Path is null ? $"{b.Type}: " : $"{b.Type} ({b.Path}): ";
                var line = prefix + b.Content.Trim() + "\n";

                if (line.Length > maxChunkChars)
                {
                    // extremely large single block: split safely
                    foreach (var piece in SplitLarge(line, maxChunkChars))
                        chunks.Add(piece.Trim());
                    continue;
                }

                if (sb.Length + line.Length > maxChunkChars)
                {
                    if (sb.Length > 0)
                    {
                        chunks.Add(sb.ToString().Trim());
                        sb.Clear();
                    }
                }

                sb.Append(line);
            }

            if (sb.Length > 0)
                chunks.Add(sb.ToString().Trim());

            return chunks;
        }

        private static IEnumerable<string> SplitLarge(string text, int max)
        {
            int i = 0;
            while (i < text.Length)
            {
                int take = Math.Min(max, text.Length - i);
                yield return text.Substring(i, take);
                i += take;
            }
        }
    }
}
