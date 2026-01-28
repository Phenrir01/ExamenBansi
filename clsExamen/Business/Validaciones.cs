namespace clsExamen.Business;

public class Validaciones : IValidaciones
{
    private bool disposedValue;

    public bool ValidarTexto(string texto)
    {
        bool result = false;
        result = !string.IsNullOrEmpty(texto) && !string.IsNullOrWhiteSpace(texto);
        return result;
    }

    public bool ValidarNumero(string numero)
    {
        bool result = false;
        int num = 0;
        try
        {
            num = int.Parse(numero);
            if (num <= 0) result = false;
            result = true;
        }
        catch ( Exception ex )
        {
            result = false;
        }
        return result;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                // TODO: eliminar el estado administrado (objetos administrados)
            }

            // TODO: liberar los recursos no administrados (objetos no administrados) y reemplazar el finalizador
            // TODO: establecer los campos grandes como NULL
            disposedValue = true;
        }
    }

    // // TODO: reemplazar el finalizador solo si "Dispose(bool disposing)" tiene código para liberar los recursos no administrados
    // ~Validaciones()
    // {
    //     // No cambie este código. Coloque el código de limpieza en el método "Dispose(bool disposing)".
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // No cambie este código. Coloque el código de limpieza en el método "Dispose(bool disposing)".
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
