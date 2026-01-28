using System.Diagnostics.CodeAnalysis;

namespace WSApiExamen.Domain.Abstracciones;

public class Result<TValue> : Result
{
    private readonly TValue? _value;

    protected internal Result(TValue value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    [NotNull]
    public TValue Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("No se puede obtener el valor de un resultado fallido.");

    public static implicit operator Result<TValue>(TValue value) => Create(value);


}
