using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Commands.Property
{
    public class CreatePropertyCommand : ICommand<Guid>
    {
        public Address Address { get; set; }
        public string Description { get; set; }
        public List<string> ImagesUrl { get; set; }
        public Guid LandlordId { get; set; }
    }
}
