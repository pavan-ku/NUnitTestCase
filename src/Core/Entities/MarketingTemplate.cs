using Naava.Core.Entities.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace Naava.Core.Entities
{
    public class MarketingTemplate : AuditableEntity
    {
        public string? name { get; set; }
        public string? shortname { get; set; }

        [Required]
        [StringLength(200)]
        public string? description { get; set; }

        [Required]
        public string? templatedetails { get; set; }
        public string? TemplateBody { get; set; }
    }

}
