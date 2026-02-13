using Naava.Application.DTO.Auditable;


namespace Naava.Application.DTO.ReceivedStock
{
    public record ReceivedStockResponse : AuditableResponse
    {
        public DateTime date { get; set; }
        public string productName { get; set; }
        public string batchNo { get; set; }
        public string barCode { get; set; }
        public int quantity { get; set; }

    }
}
