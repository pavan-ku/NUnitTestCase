namespace Naava.Application.DTO.ReceiveInvoicePayment
{
    public record InvoiceResponse
    {
        public DateTime ServiceDate { get; set; }
        public string ProcedureCode { get; set; }
        public double BilledAmount { get; set; }
        public double ProvidedDiscount { get; set; }
        public double PatientResposblity { get; set; }
        public double Total { get; set; }
        public string Payment { get; set; }
        public double Balance { get; set; }
    }
}
