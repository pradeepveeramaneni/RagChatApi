using RagChatApi.Models;
using RagChatApi.TextExtractors;
using RagChatApi.Utils;
using System.Text.Json;

namespace RagChatApi.Services
{
    public interface IDocumentExtractor
    {
        Task<List<SemanticBlock>> ExtractAsync(IFormFile file, CancellationToken ct = default);
    }
    public class UniversalDocumentExtractor: IDocumentExtractor
    {
        private readonly PdfTextExtractor _pdfText;
        private readonly DocxTextExtractor _docText;
        private readonly CsvTextExtractor _csvText;

        public UniversalDocumentExtractor(PdfTextExtractor pdfText, DocxTextExtractor docText, CsvTextExtractor csvText)
        {
            _pdfText = pdfText;
            _docText = docText;
            _csvText = csvText;
        }
        public async Task<List<SemanticBlock>> ExtractAsync(IFormFile file, CancellationToken ct = default)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            return ext switch
            {
                ".pdf" => _pdfText.ExtractAsync(file),
                ".docx" => _docText.ExtractDocx(file),
                ".csv" => _csvText.ExtractCsv(file),
                ".json" => await ExtractAsync(file, ct),
                ".txt" => await ExtractAsync(file, ct),
                _ => throw new NotSupportedException("Supported: PDF, DOCX, CSV, JSON, TXT")
            };
        }

        // ---------- JSON ----------
        private static async Task<List<SemanticBlock>> ExtractJsonAsync(IFormFile file, CancellationToken ct)
        {
            using var sr = new StreamReader(file.OpenReadStream());
            var json = await sr.ReadToEndAsync(ct);

            var blocks = new List<SemanticBlock>();
            using var doc = JsonDocument.Parse(json);

            TraverseJson(doc.RootElement, "$", blocks);
            return blocks;
        }

        private static void TraverseJson(JsonElement el, string path, List<SemanticBlock> blocks)
        {
            switch (el.ValueKind)
            {
                case JsonValueKind.Object:
                    blocks.Add(new SemanticBlock
                    {
                        Type = BlockType.JsonObject,
                        Path = path,
                        Content = el.ToString()
                    });

                    foreach (var p in el.EnumerateObject())
                        TraverseJson(p.Value, $"{path}.{p.Name}", blocks);
                    break;

                case JsonValueKind.Array:
                    blocks.Add(new SemanticBlock
                    {
                        Type = BlockType.JsonArray,
                        Path = path,
                        Content = el.ToString()
                    });
                    break;

                case JsonValueKind.String:
                case JsonValueKind.Number:
                case JsonValueKind.True:
                case JsonValueKind.False:
                case JsonValueKind.Null:
                    blocks.Add(new SemanticBlock
                    {
                        Type = BlockType.KeyValue,
                        Path = path,
                        Content = el.ToString()
                    });
                    break;
            }


        }

        // ---------- TXT ----------
        private static async Task<List<SemanticBlock>> ExtractTxtAsync(IFormFile file, CancellationToken ct)
        {
            using var sr = new StreamReader(file.OpenReadStream());
            var text = await sr.ReadToEndAsync(ct);

            return SplitParagraph.SplitParagraphs(text)
                .Select(p => new SemanticBlock { Type = BlockType.Paragraph, Content = p })
                .ToList();
        }

    }
}
