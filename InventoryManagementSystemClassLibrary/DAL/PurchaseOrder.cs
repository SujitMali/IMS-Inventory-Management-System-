using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Microsoft.Practices.EnterpriseLibrary.Data;
using InventoryManagementSystemClassLibrary.Model;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using System.Web;

namespace InventoryManagementSystemClassLibrary.DAL
{
    public class PurchaseOrders
    {
        private Database db;

        #region PurchaseOrders()
        public PurchaseOrders()
        {
            db = DatabaseFactory.CreateDatabase();
        }
        #endregion


        #region Properties
        public int PurchaseOrderId { get; set; }
        public DateTime PODate { get; set; }
        public string POSrNumber { get; set; }
        public int VendorId { get; set; }
        public int? VendorContactId { get; set; }
        public string OrderNotes { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public byte LKPPurchaseOrderStatusId { get; set; }
        public string PaymentTerms { get; set; }
        public bool InvoiceReceived { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
        public string VendorName { get; set; }
        public string ContactPerson { get; set; }
        public string PurchaseOrderStatus { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }

        public string VendorFilter { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? CategoryId { get; set; }
        public string ProductIdList { get; set; }
        public string StatusIds { get; set; }

        public string SortColumn { get; set; }
        public string SortDirection { get; set; }

        public List<PurchaseOrderDetailModel> Details { get; set; } = new List<PurchaseOrderDetailModel>();
        public List<PurchaseOrderDocumentModel> Documents { get; set; } = new List<PurchaseOrderDocumentModel>();
        #endregion


        /// <summary>
        /// Loads a specific PurchaseOrder by PurchaseOrderId.
        /// </summary>
        /// <returns>True if load is successful; otherwise false.</returns>
        #region Load()
        public bool Load()
        {
            try
            {
                if (this.PurchaseOrderId > 0)
                {
                    DbCommand cmd = db.GetStoredProcCommand("PurchaseOrdersGetById");

                    db.AddInParameter(cmd, "@PurchaseOrderId", DbType.Int32, this.PurchaseOrderId);

                    DataSet ds = db.ExecuteDataSet(cmd);

 
                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables[0].Rows[0];

                        if (row["POSrNumber"] != DBNull.Value)
                            this.POSrNumber = row["POSrNumber"].ToString();
                        else
                            this.POSrNumber = null;

                        if (row["PODate"] != DBNull.Value)
                            this.PODate = Convert.ToDateTime(row["PODate"]);
                        else
                            this.PODate = DateTime.MinValue;

                        if (row["VendorId"] != DBNull.Value)
                            this.VendorId = Convert.ToInt32(row["VendorId"]);
                        else
                            this.VendorId = 0;

                        if (row["VendorContactId"] != DBNull.Value)
                            this.VendorContactId = Convert.ToInt32(row["VendorContactId"]);
                        else
                            this.VendorContactId = null;

                        if (row["OrderNotes"] != DBNull.Value)
                            this.OrderNotes = row["OrderNotes"].ToString();
                        else
                            this.OrderNotes = null;

                        if (row["ExpectedDeliveryDate"] != DBNull.Value)
                            this.ExpectedDeliveryDate = Convert.ToDateTime(row["ExpectedDeliveryDate"]);
                        else
                            this.ExpectedDeliveryDate = null;

                        if (row["ActualDeliveryDate"] != DBNull.Value)
                            this.ActualDeliveryDate = Convert.ToDateTime(row["ActualDeliveryDate"]);
                        else
                            this.ActualDeliveryDate = null;

                        if (row["PaymentTerms"] != DBNull.Value)
                            this.PaymentTerms = row["PaymentTerms"].ToString();
                        else
                            this.PaymentTerms = null;

                        if (row["InvoiceReceived"] != DBNull.Value)
                            this.InvoiceReceived = Convert.ToBoolean(row["InvoiceReceived"]);
                        else
                            this.InvoiceReceived = false;

                        if (row["LKPPurchaseOrderStatusId"] != DBNull.Value)
                            this.LKPPurchaseOrderStatusId = Convert.ToByte(row["LKPPurchaseOrderStatusId"]);
                        else
                            this.LKPPurchaseOrderStatusId = 0;

                    }

                    this.Details = new List<PurchaseOrderDetailModel>();
                    if (ds.Tables.Count > 1)
                    {
                        foreach (DataRow row in ds.Tables[1].Rows)
                        {
                            this.Details.Add(new PurchaseOrderDetailModel
                            {
                                PurchaseOrderDetailId = Convert.ToInt32(row["PurchaseOrderDetailId"]),
                                ProductId = Convert.ToInt32(row["ProductId"]),
                                ProductName = row["ProductName"]?.ToString(),
                                Quantity = row["Quantity"] != DBNull.Value ? Convert.ToInt32(row["Quantity"]) : 0,
                                Price = row["Price"] != DBNull.Value ? Convert.ToDecimal(row["Price"]) : 0
                            });
                        }
                    }


                    this.Documents = new List<PurchaseOrderDocumentModel>();
                    if (ds.Tables.Count > 2)
                    {
                        foreach (DataRow row in ds.Tables[2].Rows)
                        {
                            this.Documents.Add(new PurchaseOrderDocumentModel
                            {
                                PurchaseOrderDocumentId = Convert.ToInt32(row["PurchaseOrderDocumentId"]),
                                DocumentName = row["DocumentName"]?.ToString(),
                                DocumentFileName = row["DocumentFileName"]?.ToString(),
                                Notes = row["Notes"]?.ToString()
                            });
                        }
                    }

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return false;
            }
        }
        #endregion


        #region GetPurchaseOrdersList(PurchaseOrderModel model)
        public PurchaseOrderModel GetPurchaseOrdersList(PurchaseOrderModel model)
        {
            List<PurchaseOrderModel> tempPurchaseOrderList = new List<PurchaseOrderModel>();

            try
            {
                DbCommand cmd = db.GetStoredProcCommand("PurchaseOrdersGetList");

                if (model.PageNumber > 0)
                    db.AddInParameter(cmd, "@PageNumber", DbType.Int32, model.PageNumber);
                else
                    db.AddInParameter(cmd, "@PageNumber", DbType.Int32, 1);

                if (model.PageSize > 0)
                    db.AddInParameter(cmd, "@PageSize", DbType.Int32, model.PageSize);
                else
                    db.AddInParameter(cmd, "@PageSize", DbType.Int32, 10);

                if (!string.IsNullOrEmpty(model.VendorName))
                    db.AddInParameter(cmd, "@VendorName", DbType.String, model.VendorName);
                else
                    db.AddInParameter(cmd, "@VendorName", DbType.String, DBNull.Value);

                if (model.StartDate.HasValue)
                    db.AddInParameter(cmd, "@StartDate", DbType.Date, model.StartDate.Value);
                else
                    db.AddInParameter(cmd, "@StartDate", DbType.Date, DBNull.Value);

                if (model.EndDate.HasValue)
                    db.AddInParameter(cmd, "@EndDate", DbType.Date, model.EndDate.Value);
                else
                    db.AddInParameter(cmd, "@EndDate", DbType.Date, DBNull.Value);

                if (model.CategoryId.HasValue)
                    db.AddInParameter(cmd, "@CategoryId", DbType.Int32, model.CategoryId.Value);
                else
                    db.AddInParameter(cmd, "@CategoryId", DbType.Int32, DBNull.Value);

                if (!string.IsNullOrEmpty(model.ProductIdListIntoSTRING))
                    db.AddInParameter(cmd, "@ProductIdList", DbType.String, model.ProductIdListIntoSTRING);
                else
                    db.AddInParameter(cmd, "@ProductIdList", DbType.String, DBNull.Value);

                if (!string.IsNullOrEmpty(model.PurchaseOrderStatusIdListIntoSTRING))
                    db.AddInParameter(cmd, "@StatusIds", DbType.String, model.PurchaseOrderStatusIdListIntoSTRING);
                else
                    db.AddInParameter(cmd, "@StatusIds", DbType.String, DBNull.Value);

                if (!string.IsNullOrEmpty(model.SortColumn))
                    db.AddInParameter(cmd, "@SortColumn", DbType.String, model.SortColumn);
                else
                    db.AddInParameter(cmd, "@SortColumn", DbType.String, "PO Date");

                if (!string.IsNullOrEmpty(model.SortDirection))
                    db.AddInParameter(cmd, "@SortDirection", DbType.String, model.SortDirection);
                else
                    db.AddInParameter(cmd, "@SortDirection", DbType.String, "DESC");


                DataSet ds = db.ExecuteDataSet(cmd);

                if (ds.Tables.Count >= 2)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        int TempPOId = Convert.ToInt32(row["PurchaseOrderId"]);
                        string TempPONumber = row["PO Number"].ToString();
                        DateTime TempPODate = Convert.ToDateTime(row["PO Date"]);
                        DateTime? TempExpectedDelDate = row["Expected Del Date"] as DateTime?;
                        string TempVendorName = row["Vendor"].ToString();
                        string TempContactPerson = row["Vendor Contact"]?.ToString();
                        string TempStatus = row["Status"].ToString();
                        string TempProductName = row["Product"]?.ToString();
                        int TempQuantity = row["Quantity"] != DBNull.Value ? Convert.ToInt32(row["Quantity"]) : 0;
                        decimal TempPrice = row["Price"] != DBNull.Value ? Convert.ToDecimal(row["Price"]) : 0;

                        
                        PurchaseOrderModel alreadyPurchaseOrderList = null;
                        foreach (var PurOrdModel in tempPurchaseOrderList)
                        {
                            if (PurOrdModel.PurchaseOrderId == TempPOId)
                            {
                                alreadyPurchaseOrderList = PurOrdModel;
                                break;
                            }
                        }


                        if (alreadyPurchaseOrderList == null)
                        {
                            alreadyPurchaseOrderList = new PurchaseOrderModel
                            {
                                PurchaseOrderId = TempPOId,
                                POSrNumber = TempPONumber,
                                PODate = TempPODate,
                                ExpectedDeliveryDate = TempExpectedDelDate,
                                VendorName = TempVendorName,
                                ContactPerson = TempContactPerson,
                                PurchaseOrderStatus = TempStatus,
                                PurchaseOrderDetailsList = new List<PurchaseOrderDetailModel>(),
                                TotalPrice = 0
                            };

                            tempPurchaseOrderList.Add(alreadyPurchaseOrderList);
                        }

                        alreadyPurchaseOrderList.PurchaseOrderDetailsList.Add(new PurchaseOrderDetailModel
                        {
                            ProductName = TempProductName,
                            Quantity = TempQuantity,
                            Price = TempPrice
                        });

                        alreadyPurchaseOrderList.TotalPrice += TempQuantity * TempPrice;
                    }

                    model.TotalRecords = Convert.ToInt32(ds.Tables[1].Rows[0]["TotalRecords"]);
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }

            model.OrderList = tempPurchaseOrderList;
            return model;
        }
        #endregion


        #region Upsert(PurchaseOrderModel model)
        public bool Upsert(PurchaseOrderModel model)
        {
            bool isSuccess = false;
            try
            {
                DbCommand cmd = db.GetStoredProcCommand("PurchaseOrderUpsert");

                db.AddInParameter(cmd, "@PurchaseOrderId", DbType.Int32, model.PurchaseOrderId);
                db.AddInParameter(cmd, "@PODate", DbType.Date, model.PODate);
                db.AddInParameter(cmd, "@VendorId", DbType.Int32, model.VendorId);
                db.AddInParameter(cmd, "@VendorContactId", DbType.Int32, model.VendorContactId);

                if (string.IsNullOrEmpty(model.OrderNotes))
                    db.AddInParameter(cmd, "@OrderNotes", DbType.String, DBNull.Value);
                else
                    db.AddInParameter(cmd, "@OrderNotes", DbType.String, model.OrderNotes);

                if (model.ExpectedDeliveryDate.HasValue)
                    db.AddInParameter(cmd, "@ExpectedDeliveryDate", DbType.Date, model.ExpectedDeliveryDate);
                else
                    db.AddInParameter(cmd, "@ExpectedDeliveryDate", DbType.Date, DBNull.Value);

                db.AddInParameter(cmd, "@LKPPurchaseOrderStatusId", DbType.Int32, model.LKPPurchaseOrderStatusId);

                if (string.IsNullOrEmpty(model.PaymentTerms))
                    db.AddInParameter(cmd, "@PaymentTerms", DbType.String, DBNull.Value);
                else
                    db.AddInParameter(cmd, "@PaymentTerms", DbType.String, model.PaymentTerms);

                db.AddInParameter(cmd, "@InvoiceReceived", DbType.Boolean, model.InvoiceReceived);
                db.AddInParameter(cmd, "@CreatedBy", DbType.Int32, model.CreatedBy);

                if (model.PurchaseOrderId > 0)
                    db.AddInParameter(cmd, "@LastModifiedBy", DbType.Int32, model.CreatedBy);
                else
                    db.AddInParameter(cmd, "@LastModifiedBy", DbType.Int32, DBNull.Value);
                

                DataTable orderDetailsTvp = new DataTable();
                orderDetailsTvp.Columns.Add("ProductId", typeof(int));
                orderDetailsTvp.Columns.Add("Quantity", typeof(int));
                orderDetailsTvp.Columns.Add("Price", typeof(decimal));
                orderDetailsTvp.Columns.Add("CreatedBy", typeof(int));

                foreach (var detail in model.PurchaseOrderDetailsList)
                {
                    orderDetailsTvp.Rows.Add(detail.ProductId, detail.Quantity, detail.Price, model.CreatedBy);
                }

                var orderDetailsParam = new SqlParameter("@OrderDetails", SqlDbType.Structured)
                {
                    TypeName = "PurchaseOrderDetailsType",
                    Value = orderDetailsTvp
                };
                cmd.Parameters.Add(orderDetailsParam);

        
                DataTable documentTable = new DataTable();
                documentTable.Columns.Add("DocumentName", typeof(string));
                documentTable.Columns.Add("DocumentFileName", typeof(string));
                documentTable.Columns.Add("Notes", typeof(string));
                documentTable.Columns.Add("CreatedBy", typeof(int));

                foreach (var doc in model.UploadedDocsList ?? new List<PurchaseOrderDocumentModel>())
                {
                    if (doc?.File != null && doc.File.ContentLength > 0)
                    {
                        string ext = Path.GetExtension(doc.File.FileName);
                        string uniqueFileName = Guid.NewGuid() + ext;

                        string basePath = ConfigurationManager.AppSettings["PathForUploadFileWhileNewPurchaseOrderCreate"];
                        string fullPath = HttpContext.Current.Server.MapPath(basePath);

                        if (!Directory.Exists(fullPath))
                            Directory.CreateDirectory(fullPath);

                        string savePath = Path.Combine(fullPath, uniqueFileName);
                        doc.File.SaveAs(savePath);

                        documentTable.Rows.Add(
                            Path.GetFileName(doc.File.FileName),
                            uniqueFileName,
                            string.IsNullOrWhiteSpace(doc.Notes) ? DBNull.Value : (object)doc.Notes.Trim(),
                            model.CreatedBy
                        );
                    }
                    else
                    {
                        documentTable.Rows.Add(
                            doc.DocumentName,
                            doc.DocumentFileName,
                            string.IsNullOrWhiteSpace(doc.Notes) ? DBNull.Value : (object)doc.Notes.Trim(),
                            model.CreatedBy
                        );

                    }
                }

                var docParam = new SqlParameter("@Documents", SqlDbType.Structured)
                {
                    TypeName = "PurchaseOrderDocumentsType",
                    Value = documentTable
                };
                cmd.Parameters.Add(docParam);

                db.AddOutParameter(cmd, "@IsSuccess", DbType.Boolean, 1);
                db.ExecuteNonQuery(cmd);
                isSuccess = Convert.ToBoolean(db.GetParameterValue(cmd, "@IsSuccess"));
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, model.CreatedBy);
                Errors.LogErrorToFile(ex);
                isSuccess = false;
            }

            return isSuccess; 
        }
        #endregion


    }
}
