

using MongoDB.Bson.Serialization.Attributes;

namespace Naava.Core.Entities
{
    /// <summary>  
    /// A non-instantiable base entity which defines   
    /// members available across all entities.  
    /// </summary>  
    public class EntityBase
    {
        [BsonId]
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}