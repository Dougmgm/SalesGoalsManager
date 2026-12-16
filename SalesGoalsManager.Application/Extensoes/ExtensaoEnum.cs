namespace SalesGoalsManager.Application.Extensoes
{
    public static class ExtensaoEnum
    {
        public static bool IsEmpty<T>(this T enumerationValue) where T : struct, Enum
        {
            return Convert.ToInt32(enumerationValue) == 0;
        }
    }
}
