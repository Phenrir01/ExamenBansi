namespace WSApiExamen.Domain.Abstracciones;

public record Error (string Code, string Message)
{
    public static Error None => new(string.Empty, string.Empty);

    public static Error NullValue => new("Error.ValorNulo", "El valor no puede ser nulo.");
}

