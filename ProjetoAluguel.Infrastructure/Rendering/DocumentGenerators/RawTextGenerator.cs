using ProjetoAluguel.Application.Documents.Contract;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Enums;
using System.Text;
using System.Text.Json;

namespace ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators
{
    public class RawTextGenerator : IDocumentBuilder
    {
        public RenderingTypeEnum Type => RenderingTypeEnum.RawText;

        public Task<string> BuildAsync(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var sb = new StringBuilder();

            // ===== TITLE =====
            if (root.TryGetProperty("title", out var title))
            {
                sb.AppendLine(NormalizeLineBreaks(title.GetProperty("text").GetString()));
                sb.AppendLine();
            }

            // ===== HEADER =====
            var header = root.GetProperty("header");
            sb.AppendLine(NormalizeLineBreaks(header.GetProperty("title").GetString()));
            sb.AppendLine();

            sb.AppendLine(
                NormalizeLineBreaks(
                    header.GetProperty("landlord").GetProperty("label").GetString() +
                    header.GetProperty("landlord").GetProperty("content").GetString()
                )
            );

            sb.AppendLine(
                NormalizeLineBreaks(
                    header.GetProperty("tenant").GetProperty("label").GetString() +
                    header.GetProperty("tenant").GetProperty("content").GetString()
                )
            );

            sb.AppendLine();

            // ===== BODY =====
            var body = root.GetProperty("body");
            sb.AppendLine(NormalizeLineBreaks(body.GetProperty("title").GetString()));
            sb.AppendLine();

            foreach (var clause in body.GetProperty("clauses").EnumerateArray()
                     .OrderBy(c => c.GetProperty("order").GetInt32()))
            {
                sb.AppendLine(NormalizeLineBreaks(clause.GetProperty("title").GetString()));

                foreach (var paragraph in clause.GetProperty("paragraphs").EnumerateArray())
                {
                    sb.AppendLine(NormalizeLineBreaks(paragraph.GetProperty("text").GetString()));
                    sb.AppendLine();
                }
            }

            // ===== FOOTER =====
            var footer = root.GetProperty("footer");
            sb.AppendLine();
            sb.AppendLine(NormalizeLineBreaks(footer.GetProperty("title").GetString()));
            sb.AppendLine();

            sb.AppendLine(NormalizeLineBreaks(footer.GetProperty("landlord").GetProperty("label").GetString()));
            sb.AppendLine();

            sb.AppendLine(NormalizeLineBreaks(footer.GetProperty("tenant").GetProperty("label").GetString()));
            sb.AppendLine();

            sb.AppendLine(NormalizeLineBreaks(footer.GetProperty("witness").GetProperty("label").GetString()));
            sb.AppendLine();

            sb.AppendLine(NormalizeLineBreaks(footer.GetProperty("date").GetProperty("label").GetString()));

            return Task.FromResult(sb.ToString());
        }

        private static string NormalizeLineBreaks(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            return text
                .Replace("\r\n", Environment.NewLine)
                .Replace("\n", Environment.NewLine)
                .Replace("\r", Environment.NewLine);
        }

    }
}
