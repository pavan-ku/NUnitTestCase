using Naava.Application.DTO.Auditable;
namespace Naava.Application.DTO.ReceivedStock
{
    public record ReceivedStockRequest : AuditableRequest
    {
        public DateTime Date { get; set; }
        public string ProductName { get; set; }
        public string BatchNo { get; set; }
        public string BarCode { get; set; }
        public int Quantity { get; set; }
    }
}
