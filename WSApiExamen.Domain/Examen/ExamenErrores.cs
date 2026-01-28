using WSApiExamen.Domain.Abstracciones;

namespace WSApiExamen.Domain.Examen;

public class ExamenErrores
{
    public static Error NombreInvalido = new("UsuarioErrores.PasswordInvalido", "El nombre del examen es invalido.");
    public static Error DescripcionInvalido = new("UsuarioErrores.CorreoElectronicoInvalido", "La descripción del examen es invalida.");
    public static Error ExamenNoEncontrado = new("UsuarioErrores.UsuarioNoEncontrado", "El examen no fue encontrado.");
}
