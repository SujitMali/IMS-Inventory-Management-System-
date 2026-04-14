using System;

namespace InventoryManagementSystemClassLibrary.Model
{
    public class ProductCategoryModel
    {
        public byte LKPProductCategoryId { get; set; }
        public string ProductCategory { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public string ShortCode { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
    }
}

