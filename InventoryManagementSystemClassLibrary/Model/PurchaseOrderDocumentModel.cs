using System;
using System.ComponentModel.DataAnnotations;
using System.Web;


namespace InventoryManagementSystemClassLibrary.Model
{
    public class PurchaseOrderDocumentModel
    {
        public int PurchaseOrderDocumentId { get; set; }
        public int PurchaseOrderId { get; set; }

        public string DocumentName { get; set; }
        public string DocumentFileName { get; set; }
        public string Notes { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }

        public HttpPostedFileBase File { get; set; }
    }

}
