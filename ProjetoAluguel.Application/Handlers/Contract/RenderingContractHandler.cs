using MediatR;
using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.Contract;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class RenderingContractHandler : IRequestHandler<RenderingContractCommand, string>
    {
        private readonly ILogger<RenderingContractHandler> _logger;
        private readonly IContractRepository _contractRepository;
        private readonly ITemplateRenderer _templateRenderer;

        public RenderingContractHandler(
            ILogger<RenderingContractHandler> logger,
            IContractRepository contractRepository,
            ITemplateRenderer templateRenderer)
        {
            _logger = logger;
            _contractRepository = contractRepository;
            _templateRenderer = templateRenderer;
        }

        public async Task<string> Handle(RenderingContractCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Iniciando a renderização do contrato com ID: {ContractId}", request.Id);

            var contractToRender = await _contractRepository.GetByIdForRenderingAsync(request.Id)
                ?? throw new KeyNotFoundException($"Contrato com ID {request.Id} não encontrado.");

            ContractRenderingDto contractRenderingDto = 
                new(contractToRender.Property, contractToRender.Tenant, contractToRender.Property.Landlord, contractToRender, contractToRender.TemplateVersion.Content) { };

            // converte para json
            var converted = _templateRenderer.BuildDocument(contractRenderingDto);

            // monta o documento final conforme o tipo de renderização solicitado

            // Por enquanto, retornamos uma string de exemplo
            await Task.CompletedTask; // Simular operação assíncrona
            return $"Contrato renderizado com ID: {request.Id} e Tipo de Renderização: {request.RenderingType}";
        }
    }
}
