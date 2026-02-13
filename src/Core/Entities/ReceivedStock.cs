using Naava.Core.Entities.BaseEntity;
namespace Naava.Core.Entities
{
    public class ReceivedStock : AuditableEntity
    {
        public DateTime Date { get; set; }
        public string ProductName { get; set; }
        public string BatchNo { get; set; }
        public string BarCode { get; set; }
        public int Quantity { get; set; }
    }
}
