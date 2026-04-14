using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using InventoryManagementSystemClassLibrary.Model;

namespace InventoryManagementSystemClassLibrary.DAL
{
    public class ProductCategory
    {
        private Database db;

        #region ProductCategories()
        public ProductCategory()
        {
            this.db = DatabaseFactory.CreateDatabase();
        }
        #endregion

        #region GetProductCategoriesList()
        public List<ProductCategoryModel> GetProductCategoriesList()
        {
            List<ProductCategoryModel> categories = new List<ProductCategoryModel>();
            try
            {
                DbCommand cmd = db.GetStoredProcCommand("ProductCategoriesGetList");
                using (IDataReader reader = db.ExecuteReader(cmd))
                {
                    while (reader.Read())
                    {
                        categories.Add(new ProductCategoryModel
                        {
                            LKPProductCategoryId = (byte)reader["LKPProductCategoryId"],
                            ProductCategory = reader["ProductCategory"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }
            return categories;
        }
        #endregion

    }
}
