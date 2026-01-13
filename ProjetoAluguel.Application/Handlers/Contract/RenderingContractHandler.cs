using MediatR;
using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class RenderingContractHandler : IRequestHandler<RenderingContractCommand, string>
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

        public async Task<string> Handle(RenderingContractCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Iniciando a renderização do contrato com ID: {ContractId}", request.Id);

            var contractToRender = await _contractRepository.GetByIdForRenderingAsync(request.Id)
                ?? throw new KeyNotFoundException($"Contrato com ID {request.Id} não encontrado.");

            ContractRenderingDto contractRenderingDto =
                new(contractToRender.Property, contractToRender.Tenant, contractToRender.Property.Landlord, contractToRender, contractToRender.TemplateVersion.Content) { };

            // converte para json
            var buidedJson = _templateRenderer.BuildDocument(contractRenderingDto);

            var builder = _builder.Get(request.RenderingType);
            var document = await builder.BuildAsync(buidedJson);


            return document;
        }
    }
}
