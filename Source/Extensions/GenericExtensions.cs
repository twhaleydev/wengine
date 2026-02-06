namespace WEngine_SDL.Source.Extensions
{
    public static class GenericExtensions
    {
        public static List<T> AsList<T>(this T item)
        {
            return new List<T> { item };
        }
    }
}
