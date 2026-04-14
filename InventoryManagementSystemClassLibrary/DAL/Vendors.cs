using InventoryManagementSystemClassLibrary.Helper;
using InventoryManagementSystemClassLibrary.Model;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace InventoryManagementSystemClassLibrary.DAL
{
    public class Vendors
    {
        private Database db;

        #region Vendors()
        public Vendors()
        {
            this.db = DatabaseFactory.CreateDatabase();
        }
        #endregion

        #region GetVendorsList()
        public List<VendorModel> GetVendorsList()
        {
            List<VendorModel> vendorList = new List<VendorModel>();

            try
            {
                DbCommand cmd = db.GetStoredProcCommand("VendorGetList");
                DataSet ds = db.ExecuteDataSet(cmd);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        vendorList.Add(new VendorModel
                        {
                            VendorId = Convert.ToInt32(row["VendorId"]),
                            VendorName = row["VendorName"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }

            return vendorList;
        }
        #endregion

    }
}
