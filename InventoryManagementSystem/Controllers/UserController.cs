using InventoryManagementSystem.Filters;
using InventoryManagementSystemClassLibrary.DAL;
using InventoryManagementSystemClassLibrary.Helper;
using InventoryManagementSystemClassLibrary.Model;
using System;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Controllers
{
    public class UserController : Controller
    {
        public ActionResult UserRegister(UserModel model)
        {
            try
            {
                if (model.UserInfo.FirstName != null)
                {
                    Users objUserRegisterDal = new Users();
                    bool registerStatus = objUserRegisterDal.Insert(model);
                    if (registerStatus)
                        return View("UserLogin");
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }
            return View();
        }

        public ActionResult UserLogin()
        {
            var jwtCookie = Request.Cookies["JwtToken"];

            if (jwtCookie != null && !string.IsNullOrEmpty(jwtCookie.Value))
            {
                return RedirectToAction("Index", "Product");
            }
            return View();
        }

        [HttpPost]
        public JsonResult UserLogin(UserModel model)
        {
            try
            {
                if ((model.UserCredentials.UserName != null) && (model.UserCredentials.PrimaryPassword != null))
                {
                    Users objUserRegisterDal = new Users();
                    model = objUserRegisterDal.GetUserDetailsByUserName(model.UserCredentials.UserName, model.UserCredentials.PrimaryPassword);


                    if (model != null && model.UserInfo.UserID > 0)
                    {
                        return Json(new { success = true, message = "Credentials are Correct !" });
                    }
                    else
                    {
                        return Json(new { success = false, message = "Invalid credentials." });
                    }
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return Json(new { success = false, message = "An error occurred." });
            }
            return Json(new { success = false, message = "Login failed." });
        }

        [HttpPost]
        public JsonResult GenerateSecondaryPassword(string userName)
        {
            try
            {

                Users dal = new Users();
                UserModel user = dal.GetUserDetailsByUserName(userName);

                if (user == null || user.UserInfo.UserID <= 0)
                {
                    return Json(new { success = false, message = "User not found." });
                }


                string secondaryPassword = new Random().Next(100000, 999999).ToString();
                string encryptedPassword = PasswordHasherForTwoWayEncryption.Encrypt(secondaryPassword);


                bool isSaved = dal.SaveEncryptedSecondaryPasswordToDb(user.UserInfo.UserID, encryptedPassword);
                if (!isSaved)
                {
                    return Json(new { success = false, message = "Failed to save secondary password." });
                }


                bool isSent = EmailHelper.SendSecondaryPasswordToEmail(user.UserInfo.Email, secondaryPassword);
                if (!isSent)
                {
                    return Json(new { success = false, message = "System Error ! Can't Send Email !"});
                }

                return Json(new { success = true, message = "Secondary password sent to your email." });
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return Json(new { success = false, message = "An error occurred in generating secondary password." });
            }
        }

        [HttpPost]
        public ActionResult VerifySecondaryPassword(string SecondaryPassword, string UserName, bool RememberMe = false)
        {
            try
            {
                Users objUserRegisterDal = new Users();
                UserModel objUserModel = objUserRegisterDal.GetUserDetailsByUserName(UserName);

                if (objUserModel == null)
                    return Json(new { success = false, message = "User not found." });

                if (string.IsNullOrEmpty(objUserModel.UserCredentials.SecondaryPassword))
                    return Json(new { success = false, message = "No secondary password found for " + UserName });

                string decryptedSecondaryPassword = PasswordHasherForTwoWayEncryption.Decrypt(objUserModel.UserCredentials.SecondaryPassword);

                if (SecondaryPassword != decryptedSecondaryPassword)
                    return Json(new { success = false, message = "Invalid secondary password." });

               

                int expiryMinutes = RememberMe ? 60 * 24 * 7 : 3;
                string token = JwtTokenManager.GenerateToken(objUserModel.UserInfo, expiryMinutes);

                var cookie = new HttpCookie("JwtToken", token)
                {
                    HttpOnly = true,
                    Expires = RememberMe ? DateTime.Now.AddDays(7) : DateTime.Now.AddMinutes(3)
                };
                Response.Cookies.Add(cookie);

                return Json(new
                {
                    success = true,
                    message = "Welcome ! " + objUserModel.UserInfo.FirstName + ". ",
                    redirectUrl = Url.Action("Index", "PurchaseOrder")
                });
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return Json(new { success = false, message = "Error verifying Secondary Password." });
            }
        }


        [JwtAuthenticate]
        public ActionResult ViewUserProfile (UserInfoModel model)
        {
            if (User.Identity.IsAuthenticated)
            {
                var claimsIdentity = User.Identity as ClaimsIdentity;

                var userIdClaim = claimsIdentity?.FindFirst(ClaimTypes.NameIdentifier);
                var firstNameClaim = claimsIdentity?.FindFirst(ClaimTypes.GivenName);
                var lastNameClaim = claimsIdentity?.FindFirst(ClaimTypes.Surname);
                var emailClaim = claimsIdentity?.FindFirst(ClaimTypes.Email);
                var mobileClaim = claimsIdentity?.FindFirst(ClaimTypes.MobilePhone);

                if (userIdClaim != null)
                {
                    model.UserID = int.Parse(userIdClaim.Value);
                    model.FirstName = firstNameClaim?.Value;
                    model.LastName = lastNameClaim?.Value;
                    model.Email = emailClaim?.Value;
                    model.Mobile = mobileClaim?.Value;
                }
            }
            return View("UserProfile", model);
        }


        public ActionResult Logout()
        {
            try
            {

                if (Request.Cookies["JwtToken"] != null)
                {
                    var expiredCookie = new HttpCookie("JwtToken")
                    {
                        Expires = DateTime.Now.AddDays(-1),
                        HttpOnly = true
                    };
                    Response.Cookies.Add(expiredCookie);
                }
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
            }


            return RedirectToAction("UserLogin", "User");
        }


    }
}