using System;


namespace InventoryManagementSystemClassLibrary.Model
{
    public class PurchaseOrderStatusModel
    {
        public byte LKPPurchaseOrderStatusId { get; set; }
        public string PurchaseOrderStatus { get; set; }
        public bool IsActive { get; set; }
        public string ShortCode { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
    }
}
