using System.Reflection;

namespace WEngine_SDL.Samples
{
    internal static class Sample
    {
        public static string GetPath(string relativePath)
        {
            return Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new NullReferenceException("Can't get sample file."), 
                "Samples",
                relativePath);
        }
    }
}
