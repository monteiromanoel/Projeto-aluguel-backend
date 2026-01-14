namespace ProjetoAluguel.Application.Interfaces.DocumentBuilder
{
    public interface IDocumentFormatter
    {
        string Currency(decimal value);
        string Date(DateTime value);
        string DateFull(DateTime value);
        string Number(decimal value);
        string Document(string value);
        string IdRegistryDocument(string value);
    }
}
