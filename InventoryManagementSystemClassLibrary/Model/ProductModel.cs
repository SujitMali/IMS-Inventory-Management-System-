using System;

namespace InventoryManagementSystemClassLibrary.Model
{
    public class ProductModel
    {
        public int ProductId { get; set; }
        public byte LKPProductCategoryId { get; set; }
        public string ProductName { get; set; }
        public string ProductDesc { get; set; }
        public string ModelNumber { get; set; }
        public string ShortCode { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
    }
}
