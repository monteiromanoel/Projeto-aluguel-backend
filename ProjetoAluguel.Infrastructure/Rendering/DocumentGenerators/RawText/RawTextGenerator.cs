using ProjetoAluguel.Application.Documents.Contract;
using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Domain.Enums;
using System.Text;
using System.Text.Json;

namespace ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators.RawText
{
    public class RawTextGenerator : IDocumentBuilder
    {
        public RenderingTypeEnum Type => RenderingTypeEnum.RawText;

        public Task<RenderedDocumentResultDto> BuildAsync(RenderedDocument document)
        {
            var text = BuildRawText(document);

            return Task.FromResult(new RenderedDocumentResultDto
            {
                Type = Type,
                ContentType = "text/plain",
                Text = text.Result,
                FileName = "contrato.txt"
            });
        }

        private Task<string> BuildRawText(RenderedDocument document)
        {
            var sb = new StringBuilder();

            sb.AppendLine(document.Title.ToUpper());
            sb.AppendLine();

            sb.AppendLine(document.Header.Title);
            sb.AppendLine();

            foreach (var item in document.Header.Items)
            {
                sb.Append(item.Label);
                sb.AppendLine(item.Content);
            }

            sb.AppendLine();

            foreach (var section in document.Sections)
            {
                if (!string.IsNullOrWhiteSpace(section.Title))
                {
                    sb.AppendLine(section.Title);
                    sb.AppendLine();
                }

                foreach (var p in section.Paragraphs)
                {
                    sb.AppendLine(p);
                    sb.AppendLine();
                }
            }

            if (document.Footer != null)
            {
                foreach (var s in document.Footer.Signatures)
                {
                    sb.AppendLine(s);
                }
                
                sb.AppendLine();
                sb.AppendLine(document.Footer.LocationAndDate);
            }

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
