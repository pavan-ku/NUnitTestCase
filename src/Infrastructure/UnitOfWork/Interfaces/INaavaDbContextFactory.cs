using Microsoft.EntityFrameworkCore;

namespace Naava.Infrastructure.UnitOfWork.Interfaces
{
    public interface INaavaDbContextFactory
    {
        DbContext GetContext(ContextType context);

        DbContext CreateBusinessContext(string connectionString);
    }
}
