using Naava.Application.DTO.Auditable;
using System.ComponentModel.DataAnnotations;

namespace Naava.Application.DTO.ShopProduct
{
    public record ShopProductResponse : AuditableResponse
    {
        [StringLength(50)]
        public string ProductName { get; set; }
        [StringLength(250)]
        public string? ProductDescription { get; set; }
        public string Picture { get; set; }
        public double Price { get; set; }
        public int Qty { get; set; }
    }
}
