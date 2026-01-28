namespace clsExamen.Data;

public record DataError
(
    string ErrorMessage
)
{
    public static DataError None = new(string.Empty);
}
