using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Naava.Core.Entities;
using Naava.Infrastructure.Repository.Interfaces;
using Naava.Infrastructure.Specifications;
using Naava.Infrastructure.Specifications.Interfaces;
using System.Linq.Expressions;

namespace Naava.Infrastructure.Repository
{
    /// <summary>  
    /// A MongoDB repository. Maps to a collection with the same name  
    /// as type TEntity.  
    /// </summary>  
    /// <typeparam name=”T”>Entity type for this repository</typeparam>  
    public class MongoDbRepository<TEntity> :
    IMongoDbRepository<TEntity> where
    TEntity : EntityBase
    {
        private IMongoDatabase database;
        //private IMongoCollection<TEntity> collection
        //{
        //    get
        //    {
        //        return GetCollection();
        //    }
        //}
        private IConfiguration configuration;
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
        public MongoDbRepository(IConfiguration _configuration)
        {
            configuration = _configuration;
        }

        public TEntity Insert(TEntity entity, string connectionString)
        {
            try
            {
                entity.Id = Guid.NewGuid();
                var collection = GetCollection(connectionString);
                collection.InsertOne(entity);
                return entity;
            }
            catch (Exception)
            {

                return null;
            }

        }

        public TEntity Update(TEntity entity, string connectionString)
        {

            var filter = Builders<TEntity>.Filter.Eq("Id", entity.Id);
            var collection = GetCollection(connectionString);
            if (collection.ReplaceOne(filter, entity).IsAcknowledged)
                return entity;
            else
                return null;
        }

        public async Task<bool> UpdateOneAsync(FilterDefinition<TEntity> filterDefinition, UpdateDefinition<TEntity> updateDefinition, string connectionString)
        {
            var collection = GetCollection(connectionString);
            await collection.UpdateOneAsync(filterDefinition, updateDefinition);
            return true;
        }
        //public async Task<List<TEntity>> ExecutePipeline(SortDefinition<BsonDocument>[] pipeline)
        //{
        //    var result = collection.Aggregate(pipeline).ToList();
        //    return result;
        ////}

        //public List<Chat> GetChatsWithLastMessages()
        //{
        //    var pipeline = new List<IPipelineStageDefinition>
        //{
        //    PipelineStageDefinitionBuilder.Unwind<Chat, Message>("$messages"),
        //    PipelineStageDefinitionBuilder.SortByDescending("messages.timestamp"),
        //    PipelineStageDefinitionBuilder.Group<BsonDocument, Chat>(
        //        "{ _id: '$_id', messages: { $push: '$messages' } }"),
        //    PipelineStageDefinitionBuilder.AddFields<Chat>(
        //        "{ messages: { $reverseArray: '$messages' } }"),
        //    PipelineStageDefinitionBuilder.AddFields<Chat>(
        //        "{ messages: { $slice: ['$messages', 0, 10] } }")
        //};

        //    var result = collection.Aggregate<Chat>(pipeline).ToList();
        //    return result;
        //}
        //public bool Delete(TEntity entity)
        //{
        //    var filter = Builders<TEntity>.Filter.Eq("Id", entity.Id);
        //    return collection.DeleteOne(x => x.Id == entity.Id).IsAcknowledged;
        //}

        //public IList<TEntity>
        //SearchFor(Expression<Func<TEntity, bool>> predicate)
        //{
        //    return collection
        //    .AsQueryable()
        //    .Where(predicate.Compile())
        //    .ToList();
        //}

        //public IList<TEntity> GetAll()
        //{
        //    GetCollection();
        //    return collection.Find(new BsonDocument()).ToList();
        //}

        //public TEntity GetById(Guid id)
        //{
        //    var filter = Builders<TEntity>.Filter.Eq("Id", id);

        //    return collection.Find(x => x.Id == id).FirstOrDefault();
        //}


        public async Task<List<TEntity>> GetFilteredDataAsync(Expression<Func<TEntity, bool>> filterExpression, string connectionString)
        {
            var collection = GetCollection(connectionString);

            var filter = Builders<TEntity>.Filter.Where(filterExpression);

            var query = await collection.FindAsync(filter);
            var result = await query.ToListAsync();

            return result;
        }
        public IQueryable<TEntity> Find(ISpecification<TEntity> specification = null, string connectionString = null)
        {

            return ApplySpecification(specification, connectionString);
        }
        public async Task<bool> ContainsAsync(ISpecification<TEntity> specification = null, string connectionString = null)
        {
            return await CountAsync(specification, connectionString) > 0 ? true : false;
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, string connectionString)
        {
            //return collection.AsQueryable().Where(predicate).Count();
            var result = await GetFilteredDataAsync(predicate, connectionString);
            return result.Count();
        }
        public async Task<int> CountAsync(ISpecification<TEntity> specification = null, string connectionString = null)
        {
            return ApplySpecification(specification, connectionString).Count();
        }

        #region Private Helper Methods 
        private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity> spec, string connectionString)
        {
            var collection = GetCollection(connectionString);
            return SpecificationEvaluator<TEntity>.GetQuery(collection.AsQueryable(), spec);
        }
        private void GetDatabase()
        {
            var client = new MongoClient(GetConnectionString());
            database = client.GetDatabase(GetDatabaseName());
        }

        private string GetConnectionString()
        {
            return configuration.GetConnectionString
            ("MongoDbConnectionString")
            //.Replace("DB_NAME", GetDatabaseName())
            ;
        }

        private string GetDatabaseName()
        {
            return configuration.GetValue<string>("ConnectionStrings:MongoDatabase");
            //     configuration.GetSection
            // ("MongoDbConnectionString").Value;
        }

        private IMongoCollection<TEntity> GetCollection(string connectionString)
        {
            // var connectionString = configuration.GetConnectionString ("MongoDbConnectionString");
            var mongoUrl = new MongoUrl(connectionString);
            var dbname = mongoUrl.DatabaseName;
            database = new MongoClient(mongoUrl).GetDatabase(dbname);
            var collection = database
            .GetCollection<TEntity>(typeof(TEntity).Name);
            //  collection.Indexes.CreateMany<TEntity>(new List<CreateIndexModel<TEntity>> { new CreateIndexModel<TEntity> { }, });
            //          var indexKeysDefinition = Builders<TEntity>.IndexKeys.Combine(
            //    Builders<TEntity>.IndexKeys.Descending("IsDeleted"),
            //    Builders<TEntity>.IndexKeys.Descending("CreatedDate")
            //);

            //          var indexOptions = new CreateIndexOptions
            //          {
            //              Name = "CompositeIndexName"
            //          };

            //          var model = new CreateIndexModel<TEntity>(indexKeysDefinition, indexOptions);
            //          collection.Indexes.CreateOne(model);
            return collection;
        }

        #endregion
    }

}