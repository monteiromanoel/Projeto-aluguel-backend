using ProjetoAluguel.Application.Documents.RenderingDocument;
using System.Text.Json;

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
                var renderedFooter = new FooterSection
                {
                    LocationAndDate = footer.GetProperty("date").GetProperty("label").GetString()!
                };

                if (footer.TryGetProperty("landlord", out var l))
                    renderedFooter.Signatures.Add(l.GetProperty("label").GetString()!);

                if (footer.TryGetProperty("tenant", out var t))
                    renderedFooter.Signatures.Add(t.GetProperty("label").GetString()!);

                if (footer.TryGetProperty("witness", out var w))
                    renderedFooter.Signatures.Add(w.GetProperty("label").GetString()!);

                rendered.Footer = renderedFooter;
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
    }
}
