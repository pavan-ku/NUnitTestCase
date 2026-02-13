using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class ShopProduct : AuditableEntity
    {
        [StringLength(50)]
        public string ProductName { get; set; }
        [StringLength(250)]
        public string? ProductDescription { get; set; }
        public string Picture { get; set; }
        public double Price { get; set; }
        public int? Qty { get; set; }
    }
}
