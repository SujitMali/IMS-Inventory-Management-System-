using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystemClassLibrary.Model
{
    public class PurchaseOrderDetailModel
    {
        public int PurchaseOrderDetailId { get; set; }
        public int PurchaseOrderId { get; set; }

        [Required(ErrorMessage = "Sever Side One Product Should be added !")]
        public int ProductId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }



        public string ProductName { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }


        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }
    }

}
