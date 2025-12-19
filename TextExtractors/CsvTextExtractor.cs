using CsvHelper;
using RagChatApi.Models;
using System.Globalization;
using System.Text;

namespace RagChatApi.TextExtractors
{

    public interface ICsvTextExtractor
    {
        List<SemanticBlock> ExtractCsv(IFormFile file);
    }

    public class CsvTextExtractor:ICsvTextExtractor
    {
        public List<SemanticBlock> ExtractCsv(IFormFile file)
        {
            var blocks = new List<SemanticBlock>();
            using var sr = new StreamReader(file.OpenReadStream());

            var headerLine = sr.ReadLine();
            if (headerLine == null) return blocks;

            var headers = headerLine.Split(',').Select(h => h.Trim()).ToArray();
            var header = string.Join(", ", headers);

            int rowIndex = 0;
            while (!sr.EndOfStream)
            {
                var line = sr.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;

                // Keep as row text; (advanced parsing/quotes can be added later)
                blocks.Add(new SemanticBlock
                {
                    Type = BlockType.TableRow,
                    Path = $"csv.headers=[{header}] row={rowIndex++}",
                    Content = line.Trim()
                });
            }

            return blocks;
        }
    }
}
