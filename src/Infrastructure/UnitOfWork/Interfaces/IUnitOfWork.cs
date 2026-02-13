//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using Naava.Infrastructure.Repository.Interfaces;

//namespace Naava.Infrastructure.UnitOfWork.Interfaces
//{
//    public interface IUnitOfWork

//    {
//        DbContext Context { get; }
//        void CreateTransaction();
//        void Commit();
//        void Rollback();
//        Task<int> SaveAsync(IHttpContextAccessor httpContextAccessor);


//        IRepository<T>? GenericRepository<T>(ContextType business) where T : class;
//   }
//}
//        IRepository<T> GenericRepository<T>(ContextType databaseContext) where T : class;
//    }
//}
