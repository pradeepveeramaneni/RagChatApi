using RagChatApi.Models;
using RagChatApi.Utils;
using System.Text;
using UglyToad.PdfPig;

namespace RagChatApi.TextExtractors
{

    public interface IPdfTextExtractor
    {
        List<SemanticBlock> ExtractAsync(IFormFile file, CancellationToken ct = default);
    }

    public class PdfTextExtractor : IPdfTextExtractor
    {
        public List<SemanticBlock> ExtractAsync(IFormFile file, CancellationToken ct = default)
        {
            var blocks = new List<SemanticBlock>();

            using var ms = new MemoryStream();
            file.CopyTo(ms);
            ms.Position = 0;

            using var doc = PdfDocument.Open(ms);
            foreach (var page in doc.GetPages())
            {
                var text = page.Text ?? "";
                foreach (var para in SplitParagraph.SplitParagraphs(text)) //utils folder
                {
                    blocks.Add(new SemanticBlock
                    {
                        Type = BlockType.Paragraph,
                        Content = para
                    });
                }
            }
            return blocks;
        }



        
    }
}
