using FluentValidation;
using LiteBus.Queries.Abstractions;

namespace ProjetoAluguel.Application.Behaviors
{
    public class ValidationQueryPreHandler<TQuery> : IQueryPreHandler<TQuery>
        where TQuery : LiteBus.Queries.Abstractions.IQuery
    {
        private readonly IEnumerable<IValidator<TQuery>> _validators;

        public ValidationQueryPreHandler(IEnumerable<IValidator<TQuery>> validators)
        {
            _validators = validators;
        }

        public async Task PreHandleAsync(TQuery query, CancellationToken cancellationToken = default)
        {
            if (_validators.Any())
            {
                var validationContext = new ValidationContext<TQuery>(query);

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
