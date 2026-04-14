using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using InventoryManagementSystemClassLibrary.Model;

namespace InventoryManagementSystemClassLibrary.DAL
{
    public class Products
    {
        private Database db;

        #region Prodcuts()
        public Products()
        {
            this.db = DatabaseFactory.CreateDatabase();
        }
        #endregion

        #region GetProductsList()
        public List<ProductModel> GetProductsList()
        {
            List<ProductModel> products = new List<ProductModel>();
            try
            {
                DbCommand cmd = db.GetStoredProcCommand("ProductsGetList");
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        products.Add(new ProductModel
                        {
                            ProductId = (int)reader["ProductId"],
                            ProductName = reader["ProductName"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }
            return products;
        }
        #endregion


    }
}
