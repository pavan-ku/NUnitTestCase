using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.CareSchedule;
using Naava.Application.DTO.InvoicePayment;
using Naava.Application.DTO.ReceivePayment;

namespace Naava.Application.DTO.ReceiveInvoicePayment
{
    public record ReceiveInvoicePaymentResponse : AuditableResponse
    {
        public int ReceivePaymentId { get; set; }
        public int InvoicePaymentId { get; set; }
        public int? SuperBillId { get; set; }
        public ReceivedPaymentResponse ReceivePayment { get; set; }
        public InvoicePaymentResponse InvoicePayment { get; set; }
        public CareScheduleResponse CareSchedule { get; set; }
        public InvoiceResponse InvoiceResponse { get; set; }

    }
}
