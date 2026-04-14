using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using InventoryManagementSystemClassLibrary.Model;

namespace InventoryManagementSystemClassLibrary.DAL
{
    public class PurchaseOrderStatus
    {
        private Database db;

        #region PurchaseOrderStatuses()
        public PurchaseOrderStatus()
        {
            this.db = DatabaseFactory.CreateDatabase();
        }
        #endregion

        #region GetPurchaseOrderStatusList()
        public List<PurchaseOrderStatusModel> GetPurchaseOrderStatusList()
        {
            List<PurchaseOrderStatusModel> statuses = new List<PurchaseOrderStatusModel>();
            try
            {
                DbCommand cmd = db.GetStoredProcCommand("PurchaseOrderStatusGetList");
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        statuses.Add(new PurchaseOrderStatusModel
                        {
                            LKPPurchaseOrderStatusId = (byte)reader["LKPPurchaseOrderStatusId"],
                            PurchaseOrderStatus = reader["PurchaseOrderStatus"].ToString(),
                            ShortCode = reader["ShortCode"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }
            return statuses;
        }
        #endregion

    }
}
