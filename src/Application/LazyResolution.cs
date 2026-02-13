using Microsoft.Extensions.DependencyInjection;

namespace Naava.Application
{
    public static class LazyResolution
    {
        public static IServiceCollection AddLazyResolution(this IServiceCollection services)
        {
            return services.AddTransient(
                typeof(Lazy<>),
                typeof(LazyResolution<>));
        }
    }
    public class LazyResolution<T> : Lazy<T>
    {
        public LazyResolution(IServiceProvider serviceProvider)
            : base(serviceProvider.GetRequiredService<T>)
        {
        }
    }
}
