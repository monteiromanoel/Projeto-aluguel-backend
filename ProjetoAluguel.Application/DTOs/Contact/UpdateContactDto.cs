using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoAluguel.Application.DTOs.Contact
{
    internal class UpdateContactDto
    {
        public string ContactValue { get; set; }
        public bool IsPrimary { get; set; }
    }
}
