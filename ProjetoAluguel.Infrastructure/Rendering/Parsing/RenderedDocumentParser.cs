using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Domain.Enums;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ProjetoAluguel.Infrastructure.Rendering.Parsing
{
    public static class RenderedDocumentParser
    {
        public static RenderedDocument Parse(string json)
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var rendered = new RenderedDocument();

            // Title
            if (root.TryGetProperty("title", out var title))
            {
                rendered.Title = NormalizeLineBreaks(
                    title.GetProperty("text").GetString()
                );
            }

            // Header
            if (root.TryGetProperty("header", out var header))
            {
                var headerSection = new HeaderSection
                {
                    Title = header.GetProperty("title").GetString() ?? string.Empty
                };

                foreach (var property in header.EnumerateObject())
                {
                    if (property.NameEquals("title"))
                        continue;

                    var item = property.Value;

                    if (!item.TryGetProperty("label", out var labelProp) ||
                        !item.TryGetProperty("content", out var contentProp))
                        continue;

                    headerSection.Items.Add(new HeaderItem
                    {
                        Label = labelProp.GetString() ?? string.Empty,
                        Content = contentProp.GetString() ?? string.Empty
                    });
                }

                rendered.Header = headerSection;
            }

            // Body
            if (root.TryGetProperty("body", out var body))
            {
                foreach (var clause in body.GetProperty("clauses").EnumerateArray())
                {
                    var section = new DocumentSection
                    {
                        Title = clause.GetProperty("title").GetString()
                    };

                    foreach (var p in clause.GetProperty("paragraphs").EnumerateArray())
                    {
                        section.Paragraphs.Add(
                            NormalizeLineBreaks(p.GetProperty("text").GetString())
                        );
                    }

                    rendered.Sections.Add(section);
                }
            }

            // Footer
            if (root.TryGetProperty("footer", out var footer))
            {
                var footerSection = new FooterSection();

                if (footer.TryGetProperty("title", out var footerTitle))
                    footerSection.Title = NormalizeLineBreaks(footerTitle.GetString());

                foreach (var prop in footer.EnumerateObject())
                {
                    if (prop.Name is "title")
                        continue;

                    if (!prop.Value.TryGetProperty("label", out var labelProp))
                        continue;

                    var labelText = labelProp.GetString();
                    if (string.IsNullOrWhiteSpace(labelText))
                        continue;

                    footerSection.Items.Add(new FooterItem
                    {
                        Parts = ParseFooterContent(labelText)
                    });
                }

                rendered.Footer = footerSection;
            }

            return rendered;
        }

        private static string NormalizeLineBreaks(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            return text
                .Replace("\r\n", Environment.NewLine)
                .Replace("\n", Environment.NewLine)
                .Replace("\r", Environment.NewLine);
        }

        private static List<FooterContentPart> ParseFooterContent(string text)
        {
            var parts = new List<FooterContentPart>();

            if (string.IsNullOrWhiteSpace(text))
                return parts;

            var regex = new Regex(@"\{underline\.(?<size>small|medium|large)\}",
                RegexOptions.IgnoreCase);

            var lastIndex = 0;

            foreach (Match match in regex.Matches(text))
            {
                // Texto antes do underline
                if (match.Index > lastIndex)
                {
                    parts.Add(new TextPart
                    {
                        Text = text.Substring(lastIndex, match.Index - lastIndex)
                    });
                }

                // Underline
                var sizeText = match.Groups["size"].Value.ToLowerInvariant();

                parts.Add(new UnderlinePart
                {
                    Size = sizeText switch
                    {
                        "small" => UnderlineSize.Small,
                        "medium" => UnderlineSize.Medium,
                        "large" => UnderlineSize.Large,
                        _ => UnderlineSize.Medium
                    }
                });

                lastIndex = match.Index + match.Length;
            }

            // Texto restante
            if (lastIndex < text.Length)
            {
                parts.Add(new TextPart
                {
                    Text = text.Substring(lastIndex)
                });
            }

            return parts;
        }


    }
}
