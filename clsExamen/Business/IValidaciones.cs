
namespace clsExamen.Business
{
    public interface IValidaciones : IDisposable
    {
        bool ValidarTexto(string texto);
        bool ValidarNumero(string numero);
    }
}
