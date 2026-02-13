//using Microsoft.AspNetCore.Http;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Storage;
//using Naava.Core;
//using Naava.Infrastructure.Context;
//using Naava.Infrastructure.Repository;
//using Naava.Infrastructure.Repository.Interfaces;
//using Naava.Infrastructure.UnitOfWork.Interfaces;

//namespace Naava.Infrastructure.UnitOfWork.Services
//{
//    public class UnitOfWork : IUnitOfWork, IDisposable
//    {
//        private readonly INaavaDbContextFactory _dbContextFactory;
//        private DbContext _context;
//        private bool _disposed;
//        private string _errorMessage = string.Empty;
//        private IDbContextTransaction _objTran;
//        private Dictionary<string, object> _repositories;

//        public UnitOfWork(INaavaDbContextFactory dbContextFactory)
//        {
//            _dbContextFactory = dbContextFactory;
//        }

//        //public UnitOfWork(DbContext context)
//        //{

//        //    _context = context;
//        //}

//        public void Dispose()
//        {
//            Dispose(true);
//            GC.SuppressFinalize(this);
//        }
//        //public DbContext DbContext
//        //{
//        //    get
//        //    {
//        //        if (_context == null)
//        //            SetContext(DatabaseContext.Business);
//        //        return _context;
//        //    }
//        //}
//        private void SetContext(ContextType databaseContext)
//        {
//            _context = _dbContextFactory.GetContext(databaseContext);
//        }

//        public DbContext Context => throw new NotImplementedException();

//        public void CreateTransaction()
//        {
//            _objTran = _context.Database.BeginTransaction();
//        }
//        public void Commit()
//        {
//            _objTran.Commit();
//        }
//        public void Rollback()
//        {
//            _objTran.Rollback();
//            _objTran.Dispose();
//        }

//        public async Task<int> SaveAsync(IHttpContextAccessor httpContextAccessor)
//        {
//            int returnVal = -1;
//            try
//            {
//               if(_context.GetType() == typeof(UserDbContext))
//                {
//                    UserDbContext userDbContext = (UserDbContext)_context;
//                    userDbContext.httpContextAccessor = httpContextAccessor;
//                }
//               else
//                {
//                    DataContext dataContext = (DataContext)_context;
//                    dataContext.httpContextAccessor = httpContextAccessor;
//                }
//                returnVal = await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateException dbEx)
//            {
//                throw new AppException(dbEx.Message, dbEx);
//            }
//            return returnVal;
//        }
//        public IRepository<T> GenericRepository<T>(ContextType databaseContext) where T : class
//        {
//            SetContext(databaseContext);
//            if (_repositories == null)
//                _repositories = new Dictionary<string, object>();
//            var type = typeof(T).Name;
//            if (!_repositories.ContainsKey(type))
//            {
//                var repositoryType = typeof(Repository<T>);
//                var repositoryInstance = Activator.CreateInstance(repositoryType, _context);
//                _repositories.Add(type, repositoryInstance);
//            }
//            return (Repository<T>)_repositories[type];
//        }
//        protected virtual void Dispose(bool disposing)
//        {
//            if (!_disposed)
//                if (disposing)
//                    _context.Dispose();
//            _disposed = true;
//        }

//    }
//}
