using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Application.Interfaces.Respository;
using System.Text.Json;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class RenderingContractHandler : ICommandHandler<RenderingContractCommand, RenderedDocumentResultDto>
    {
        private readonly ILogger<RenderingContractHandler> _logger;
        private readonly IContractRepository _contractRepository;
        private readonly ITemplateRenderer _templateRenderer;
        private readonly IDocumentBuilderFactory _builder;

        public RenderingContractHandler(
            ILogger<RenderingContractHandler> logger,
            IContractRepository contractRepository,
            ITemplateRenderer templateRenderer,
            IDocumentBuilderFactory builder)
        {
            _logger = logger;
            _contractRepository = contractRepository;
            _templateRenderer = templateRenderer;
            _builder = builder;
        }

        public async Task<RenderedDocumentResultDto> HandleAsync(RenderingContractCommand command, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Iniciando a renderização do contrato com ID: {ContractId}", command.Id);

            var contractToRender = await _contractRepository.GetByIdForRenderingAsync(command.Id)
                ?? throw new KeyNotFoundException($"Contrato com ID {command.Id} não encontrado.");

            ContractRenderingDto contractRenderingDto =
                new(contractToRender.Property, contractToRender.Tenant, contractToRender.Property.Landlord, contractToRender, contractToRender.TemplateVersion.Content) { };

            var rendered = _templateRenderer.BuildDocument(contractRenderingDto);

            var builder = _builder.Get(command.RenderingType);

            return await builder.BuildAsync(rendered);
        }
    }
}
