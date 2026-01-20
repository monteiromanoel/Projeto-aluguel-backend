using FluentValidation;
using LiteBus.Commands.Abstractions;

namespace ProjetoAluguel.Application.Behaviors
{
    public class ValidationCommandPreHandler<TCommand> : ICommandPreHandler<TCommand>
        where TCommand : LiteBus.Commands.Abstractions.ICommand
    {
        private readonly IEnumerable<IValidator<TCommand>> _validators;

        public ValidationCommandPreHandler(IEnumerable<IValidator<TCommand>> validators)
        {
            _validators = validators;
        }

        public async Task PreHandleAsync(TCommand command, CancellationToken cancellationToken = default)
        {
            if (_validators.Any())
            {
                var validationContext = new ValidationContext<TCommand>(command);

                var validationResults = await Task.WhenAll(
                    _validators.Select(v => v.ValidateAsync(validationContext, cancellationToken))
                );

                var failures = validationResults
                    .Where(r => r.Errors.Any())
                    .SelectMany(r => r.Errors)
                    .ToList();

                if (failures.Any())
                {
                    throw new ValidationException(failures);
                }
            }
        }
    }
}
