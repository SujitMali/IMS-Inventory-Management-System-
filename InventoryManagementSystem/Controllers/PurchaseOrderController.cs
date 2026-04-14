using InventoryManagementSystem.Filters;
using InventoryManagementSystemClassLibrary.DAL;
using InventoryManagementSystemClassLibrary.Model;
using System;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    [JwtAuthenticate]
    public class PurchaseOrderController : Controller
    {
        public ActionResult Index(PurchaseOrderModel model)
        {

            var modelTempData = Session["model"] as PurchaseOrderModel;
            if(modelTempData != null)
            {
                model = modelTempData;
            }

            Products objProductsDal = new Products();
            model.ProductList = objProductsDal.GetProductsList();

            ProductCategory objProductCategoryDal = new ProductCategory();
            model.ProductCategoryList = objProductCategoryDal.GetProductCategoriesList();

            PurchaseOrderStatus objPurchaseOrderStatusDal = new PurchaseOrderStatus();
            model.PurchaseOrderStatusList = objPurchaseOrderStatusDal.GetPurchaseOrderStatusList();
      
     

            return View(model);
        }

        [HttpPost]
        public PartialViewResult GetPurchaseOrderList(PurchaseOrderModel model)
        {
            Session["model"] = model;
            PurchaseOrders poDal = new PurchaseOrders();
            return PartialView("_PurchaseOrderTable", poDal.GetPurchaseOrdersList(model));
        }

        public ActionResult AddEditPurchaseOrderForm(PurchaseOrderModel model)
        {
            
            Products objProductsDal = new Products();
            model.ProductList = objProductsDal.GetProductsList();

            ProductCategory objProductCategoryDal = new ProductCategory();
            model.ProductCategoryList = objProductCategoryDal.GetProductCategoriesList();

            PurchaseOrderStatus objPurchaseOrderStatusDal = new PurchaseOrderStatus();
            model.PurchaseOrderStatusList = objPurchaseOrderStatusDal.GetPurchaseOrderStatusList();

            Vendors objVendorsDal = new Vendors();
            model.VendorList = objVendorsDal.GetVendorsList();

            if (model.PurchaseOrderId > 0)
            {
                PurchaseOrders poDal = new PurchaseOrders();
                poDal.PurchaseOrderId = model.PurchaseOrderId;

                if (poDal.Load())
                {
                    model.PODate = poDal.PODate;
                    model.POSrNumber = poDal.POSrNumber;
                    model.VendorId = poDal.VendorId;
                    model.VendorContactId = poDal.VendorContactId;
                    model.OrderNotes = poDal.OrderNotes;
                    model.ExpectedDeliveryDate = poDal.ExpectedDeliveryDate;
                    model.ActualDeliveryDate = poDal.ActualDeliveryDate;
                    model.PaymentTerms = poDal.PaymentTerms;
                    model.InvoiceReceived = poDal.InvoiceReceived;
                    model.LKPPurchaseOrderStatusId = poDal.LKPPurchaseOrderStatusId;
                    model.PurchaseOrderDetailsList = poDal.Details;
                    model.UploadedDocsList = poDal.Documents;
                }
            }
            return View(model);
        }



        [HttpPost]
        public ActionResult SavePurchaseOrder(PurchaseOrderModel model)
        {

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return Json(new { success = false, message = "Controller Enter Required Fields.", errors });
            }

            bool isSuccess = false;
            if (User.Identity.IsAuthenticated)
            {
                var claimsIdentity = User.Identity as ClaimsIdentity;
                var userIdClaim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim != null)
                {
                    model.CreatedBy = int.Parse(userIdClaim.Value);
                }
            }
            try
            {
                PurchaseOrders objPurchaseOrderDal = new PurchaseOrders();
                isSuccess = objPurchaseOrderDal.Upsert(model);
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, model.CreatedBy);
                Errors.LogErrorToFile(ex);
            }
            if(isSuccess)
            {
                if (model.PurchaseOrderId > 0)
                {
                    return Json(new { success = isSuccess, message = "Purchase Order Updated !" });
                }
                else
                {
                    return Json(new { success = isSuccess, message = "Purchase Order Saved !" });
                }
            }
            else
            {
                if (model.PurchaseOrderId > 0)
                {
                    return Json(new { success = isSuccess, message = "Updation Failed !" });
                }
                else
                {
                    return Json(new { success = isSuccess, message = "Failed to Create !" });
                }
            }
        }









        [HttpPost]
        public ActionResult PopulateVendorContactListByVendorId(int SearchedVendorId)
        {
            VendorsContact objVendorContactDal = new VendorsContact();
            return Json(objVendorContactDal.GetVendorContactListByVendorId(SearchedVendorId));
        }

        public ActionResult DownloadFile(string filePath, string fileName, int purchaseOrderId)
        {
            if (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(fileName))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            try
            {
                string decodedFileName = HttpUtility.UrlDecode(filePath);
                string basePath = ConfigurationManager.AppSettings["PathForUploadFileWhileNewPurchaseOrderCreate"];
                string physicalPath = Server.MapPath(Path.Combine(basePath, decodedFileName));

                if (!System.IO.File.Exists(physicalPath))
                    return HttpNotFound("File not found at: " + physicalPath);

                string contentType = MimeMapping.GetMimeMapping(fileName);
                return File(physicalPath, contentType, fileName);
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, purchaseOrderId);
                Errors.LogErrorToFile(ex);
                return new HttpStatusCodeResult(HttpStatusCode.InternalServerError, "An error occurred while processing your request.");
            }
        }


    }
}
