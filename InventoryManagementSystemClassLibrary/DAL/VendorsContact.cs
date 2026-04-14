using InventoryManagementSystemClassLibrary.Model;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace InventoryManagementSystemClassLibrary.DAL
{
    public class VendorsContact
    {
        private Database db;

        #region VendorsContact()
        public VendorsContact()
        {
            db = DatabaseFactory.CreateDatabase();
        }
        #endregion

        #region GetVendorContactListByVendorId(int vendorId)
        public List<VendorContactModel> GetVendorContactListByVendorId(int vendorId)
        {
            List<VendorContactModel> contactList = new List<VendorContactModel>();

            try
            {
                DbCommand cmd = db.GetStoredProcCommand("VendorContactGetListByVendorId");
                db.AddInParameter(cmd, "@VendorId", DbType.Int32, vendorId);

                using (DataSet ds = db.ExecuteDataSet(cmd))
                {
                    if (ds != null && ds.Tables.Count > 0)
                    {
                        foreach (DataRow row in ds.Tables[0].Rows)
                        {
                            contactList.Add(new VendorContactModel
                            {
                                VendorContactId = Convert.ToInt32(row["VendorContactId"]),
                                Name = row["Name"]?.ToString(),
                                Mobile = row["Mobile"]?.ToString(),
                                Designation = row["Designation"]?.ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }

            return contactList;
        }
        #endregion


    }
}
