using Naava.Core.Entities.BaseEntity;

namespace Naava.Core.Entities
{
    public class SupplementaryProductMaster : AuditableEntity
    {
        public string ShortName { get; set; }
        public string Description { get; set; }
        public string BatchNumber { get; set; }
        public string BarCode { get; set; }
        public DateTime DateOfManufacture { get; set; }
        public DateTime DateOfExpiry { get; set; }
        public string Picture { get; set; }
        public string WholeSalePrice { get; set; }
        public string TotalCost { get; set; }
        public string AverageCost { get; set; }
        public string RetailPrice { get; set; }
        public string SalePrice { get; set; }
        public string Margin { get; set; }
        public int VendorsId { get; set; }
        public Vendors Vendors { get; set; }
        public virtual ICollection<ReceivePayment> ReceivePayments { get; set; }
    }
}
