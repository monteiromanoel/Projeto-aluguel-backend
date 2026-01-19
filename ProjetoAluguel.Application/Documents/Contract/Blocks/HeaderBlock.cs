using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoAluguel.Application.Documents.Contract.Blocks
{
    public class HeaderBlock
    {
        public string Title { get; set; }
        public string Landlord { get; set; }
        public string Tenant { get; set; }
    }
}
