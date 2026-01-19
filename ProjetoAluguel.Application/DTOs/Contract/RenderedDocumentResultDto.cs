using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.DTOs.Contract
{
    public class RenderedDocumentResultDto
    {
        public RenderingTypeEnum Type { get; init; }

        public string ContentType { get; init; } = "";

        public string? Text { get; init; }

        public byte[]? Binary { get; init; }

        public string? FileName { get; init; }
    }
}
