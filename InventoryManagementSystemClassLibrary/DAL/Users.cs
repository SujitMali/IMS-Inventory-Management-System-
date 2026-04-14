using InventoryManagementSystemClassLibrary.Helper;
using InventoryManagementSystemClassLibrary.Model;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System;
using System.Data;
using System.Data.Common;


namespace InventoryManagementSystemClassLibrary.DAL
{
    public class Users
    {
        private Database db;

        #region UserRegister()
        public Users()
        {
            this.db = DatabaseFactory.CreateDatabase();
        }
        #endregion

        /// <summary>
        /// Inserts a new User into UserInfo and UserCredentials.
        /// </summary>
        /// <param name="model">RegisterUserModel containing both UserInfo and UserCredentials</param>
        /// <returns>True if insert successful Else it will return the False.</returns>
        #region Insert(UserRegisterModel model)
        public bool Insert(UserModel model)
        {
            try
            {
                DbCommand com = this.db.GetStoredProcCommand("UserInfoUserCredentialsInsert");

                db.AddInParameter(com, "@FirstName", DbType.String, model.UserInfo.FirstName);
                db.AddInParameter(com, "@LastName", DbType.String, model.UserInfo.LastName);
                db.AddInParameter(com, "@Email", DbType.String, model.UserInfo.Email);
                db.AddInParameter(com, "@Mobile", DbType.String, model.UserInfo.Mobile);
                db.AddInParameter(com, "@IsActive", DbType.Boolean, model.UserInfo.IsActive);
                //db.AddInParameter(com, "@CreatedBy", DbType.Int32, model.UserInfo.CreatedBy);
                db.AddInParameter(com, "@CreatedBy", DbType.Int32, 1);
                db.AddInParameter(com, "@UserName", DbType.String, model.UserCredentials.UserName);

                String HashedPassword = PasswordHasherForOneWayEncryption.GenerateHashedPassword(model.UserCredentials.PrimaryPassword);
                db.AddInParameter(com, "@PrimaryPassword", DbType.String, HashedPassword);

                db.ExecuteNonQuery(com);
                return true;
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return false;
            }
        }
        #endregion


        /// <summary>
        /// Updates the encrypted secondary password for a user in the UserCredentials table.
        /// </summary>
        /// <param name="userId">
        /// The ID of the user whose secondary password needs to be updated.
        /// </param>
        /// <param name="encryptedOtp">
        /// The encrypted version of the new secondary password.
        /// </param>
        /// <returns>
        /// Returns <c>true</c> if the update is successful; otherwise, <c>false</c>.
        /// </returns>
        #region SaveEncryptedSecondaryPasswordToDb(int userId, string encryptedOtp)
        public bool SaveEncryptedSecondaryPasswordToDb(int userId, string encryptedOtp)
        {
            try
            {
                DbCommand com = db.GetStoredProcCommand("UserCredentialUpdateSecondaryPassword");

                db.AddInParameter(com, "@UserId", DbType.Int32, userId);
                db.AddInParameter(com, "@SecondaryPassword", DbType.String, encryptedOtp);

                int rowsAffected = db.ExecuteNonQuery(com);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return false;
            }
        }
        #endregion


        /// <summary>
        /// Retrieves full user details by username, including both UserInfo and UserCredentials data.
        /// </summary>
        /// <param name="userName">
        /// </param>
        /// <param name="inputPrimaryPassword">
        /// </param>
        /// <returns>
        /// Returns a populated <see cref="UserModel"/> object if user exists and password matches (if provided);
        /// otherwise, returns <c>null</c>.
        /// </returns>
        #region GetUserDetailsByUserName(string userName, string inputPrimaryPassword = null)
        public UserModel GetUserDetailsByUserName(string userName, string inputPrimaryPassword = null)
        {
            try
            {
                DbCommand com = db.GetStoredProcCommand("UserInfoUserCredentialsGetDetailsByUserName");
                db.AddInParameter(com, "@UserName", DbType.String, userName);

                DataSet ds = db.ExecuteDataSet(com);

                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];

                    string savedHashedPassword = Convert.ToString(row["PrimaryPassword"]);

                    if (!string.IsNullOrEmpty(inputPrimaryPassword))
                    {
                        bool isPasswordValid = PasswordHasherForOneWayEncryption.IsPasswordValid(
                            inputPrimaryPassword, savedHashedPassword);

                        if (!isPasswordValid)
                        {
                            return null;
                        }
                    }

                    return new UserModel
                    {
                        UserCredentials = new UserCredentialModel
                        {
                            PrimaryPassword = savedHashedPassword,
                            SecondaryPassword = Convert.ToString(row["SecondaryPassword"])
                        },
                        UserInfo = new UserInfoModel
                        {
                            UserID = Convert.ToInt32(row["UserId"]),
                            FirstName = Convert.ToString(row["FirstName"]),
                            LastName = Convert.ToString(row["LastName"]),
                            Email = Convert.ToString(row["Email"]),
                            Mobile = Convert.ToString(row["Mobile"]),
                            IsActive = Convert.ToBoolean(row["IsActive"]),
                            CreatedOn = Convert.ToDateTime(row["CreatedOn"]),
                            LastModifiedOn = row["LastModifiedOn"] != DBNull.Value
                                ? Convert.ToDateTime(row["LastModifiedOn"])
                                : (DateTime?)null
                        }
                    };
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }

            return null;
        }
        #endregion

    }
}
