using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using RagChatApi.Models;
using System.Text;

namespace RagChatApi.TextExtractors
{
    public interface IDocxTextExtractor
    {
        List<SemanticBlock> ExtractDocx(IFormFile file);    
    }

    public class DocxTextExtractor: IDocxTextExtractor
    {
        public List<SemanticBlock> ExtractDocx(IFormFile file)
        {
            var blocks = new List<SemanticBlock>();

            using var ms = new MemoryStream();
            file.CopyTo(ms);
            ms.Position = 0;

            using var doc = WordprocessingDocument.Open(ms, false);
            var body = doc.MainDocumentPart?.Document?.Body;
            if (body == null) return blocks;

            // Simple: paragraph text blocks
            foreach (var p in body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
            {
                var text = (p.InnerText ?? "").Trim();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    blocks.Add(new SemanticBlock
                    {
                        Type = BlockType.Paragraph,
                        Content = text
                    });
                }
            }

            return blocks;
        }
    }
}
