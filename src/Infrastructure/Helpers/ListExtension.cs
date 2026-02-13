namespace Naava.Infrastructure.Helpers
{
    public static class ListExtension
    {
        public static IEnumerable<T> GetNonNullArray<T>(this IEnumerable<T>? array) where T : class
        {
            return array ?? Enumerable.Empty<T>();
        }


    }
}
