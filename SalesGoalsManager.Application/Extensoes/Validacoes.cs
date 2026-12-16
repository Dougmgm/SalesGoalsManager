namespace SalesGoalsManager.Application.Extensoes
{
    public static class Validacoes
    {
        public static bool IsNull(this object? @object)
        {
            return @object == null;
        }

        public static bool IsNullOrEmpty(this string? str)
        {
            return string.IsNullOrEmpty(str);
        }
    }
}
