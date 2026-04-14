using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystemClassLibrary.Model
{
    public class PurchaseOrderModel
    {
        public int PurchaseOrderId { get; set; }



        [Required(ErrorMessage = "Server Side sO Date is required.")]
        public DateTime PODate { get; set; }


        public string POSrNumber { get; set; }


        [Required(ErrorMessage = "Server Side Vendor is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Server Side Please select a valid Vendor.")]
        public int VendorId { get; set; }



        [Required(ErrorMessage = "Server Side Vendor Contact is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Server Side Please select a valid Vendor Contact.")]
        public int? VendorContactId { get; set; }
        public string OrderNotes { get; set; }


        [Required(ErrorMessage = "Server Side Expected Delivery Date is required.")]
        public DateTime? ExpectedDeliveryDate { get; set; }
        
        public DateTime? ActualDeliveryDate { get; set; }
        


        [Required(ErrorMessage = "Server Side Purchase Order Status is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Server Side Please select a valid status.")]
        public int LKPPurchaseOrderStatusId { get; set; }


        public string PaymentTerms { get; set; }

        [Required(ErrorMessage = "Server Side Invoice recevied Status is required.")]
        public bool InvoiceReceived { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }



        //These are also needed while bring the Vendors Contact and Status of that Purchase Order !
        public string ContactPerson { get; set; }
        public string PurchaseOrderStatus { get; set; }





        //For Bringing the Data from the SP within one Model ! 
        public List<PurchaseOrderModel> OrderList { get; set; }


        [Required(ErrorMessage = "Server Side AT LEAST ONE Product is required.")]
        public List<PurchaseOrderDetailModel> PurchaseOrderDetailsList { get; set; }

        //= new List<PurchaseOrderDetailModel>();

        [Required(ErrorMessage = "Server Side AT LEAST ONE DOCUMNETT is required.")]
        public List<PurchaseOrderDocumentModel> UploadedDocsList { get; set; }






        //For calcualting the Total Price within the dal layer as i Dont Have total Price directly stored within the databse. 
        //I will use this for calcualtion of Total Order price for that specifc Total Purchase Order.
        public decimal TotalPrice { get; set; }



        // For DropDowns on Index Page 
        public List<ProductCategoryModel> ProductCategoryList { get; set; }
        public List<ProductModel> ProductList { get; set; } = new List<ProductModel>();
        public List<PurchaseOrderStatusModel> PurchaseOrderStatusList { get; set; }
        public List<VendorModel> VendorList { get; set; }
        public List<VendorContactModel> VendorContactList { get; set; }



        //Search Filter Data
        public string VendorName { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? StartDate { get; set; }


        public List<int> ProductIdList { get; set; } = new List<int>();
        public string ProductIdListIntoSTRING => string.Join(",", ProductIdList);




        public List<byte> PurchaseOrderStatusIdList { get; set; } = new List<byte>();
        public string PurchaseOrderStatusIdListIntoSTRING => string.Join(",", PurchaseOrderStatusIdList);


        public int? CategoryId { get; set; }



        //Its for Pagination
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }



        //Its for Sorting 
        public string SortColumn { get; set; }
        public string SortDirection { get; set; }


    }
}
