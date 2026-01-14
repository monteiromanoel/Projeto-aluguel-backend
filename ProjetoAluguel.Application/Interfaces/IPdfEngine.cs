namespace ProjetoAluguel.Application.Interfaces
{
    public interface IPdfEngine
    {
        byte[] Generate(string content);
    }
}
