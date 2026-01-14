using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ProjetoAluguel.Infrastructure.Rendering.Formatting
{
    public class PtBrDocumentFormatter : IDocumentFormatter
    {
        private static readonly CultureInfo Culture = new("pt-BR");

        public string Currency(decimal value)
            => value.ToString("C", Culture);

        public string Date(DateTime value)
            => value.ToString("dd 'de' MMMM 'de' yyyy", Culture);

        public string DateFull(DateTime value)
        {
            var shortDate = value.ToString("dd/MM/yyyy", Culture);
            var longDate = value.ToString("dd 'de' MMMM 'de' yyyy", Culture);

            return $"{shortDate} ({longDate})";
        }

        public string Number(decimal value)
            => value.ToString("N2", Culture);

        public string Document(string value)
        {
            string numberOnly = Regex.Replace(value, @"\D", "");
            return Convert.ToUInt64(numberOnly).ToString(@"000\.000\.000\-00");
        }

        public string IdRegistryDocument(string value)
        {
            string numberOnly = Regex.Replace(value, @"\D", "");
            return Convert.ToUInt64(numberOnly).ToString(@"00\.000\.000\-0");
        }
    }
}
