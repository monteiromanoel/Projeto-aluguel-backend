using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Domain.Enums;
using System.Text;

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
                sb.AppendLine();

                if (!string.IsNullOrWhiteSpace(document.Footer.Title))
                {
                    sb.AppendLine(document.Footer.Title);
                    sb.AppendLine();
                }

                foreach (var item in document.Footer.Items)
                {
                    sb.AppendLine(RenderFooterItemRaw(item));
                    sb.AppendLine();
                }
            }

            return Task.FromResult(sb.ToString());
        }

        private static string RenderFooterItemRaw(FooterItem item)
        {
            var sb = new StringBuilder();

            foreach (var part in item.Parts)
            {
                switch (part)
                {
                    case TextPart text:
                        sb.Append(text.Text);
                        break;

                    case UnderlinePart underline:
                        sb.Append(new string('_', ResolveUnderlineChars(underline.Size)));
                        break;
                }
            }

            return sb.ToString();
        }

        private static int ResolveUnderlineChars(UnderlineSize size) =>
            size switch
            {
                UnderlineSize.Small => 5,
                UnderlineSize.Medium => 10,
                UnderlineSize.Large => 30,
                _ => 10
            };

    }
}
