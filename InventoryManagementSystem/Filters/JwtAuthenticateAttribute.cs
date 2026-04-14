using InventoryManagementSystemClassLibrary.Helper;
using System;
using System.Web;
using System.Web.Mvc;

namespace InventoryManagementSystem.Filters
{
    public class JwtAuthenticateAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(System.Web.Mvc.AuthorizationContext filterContext)
        {
            HttpCookie jwtCookie = filterContext.HttpContext.Request.Cookies["JwtToken"];

            if (jwtCookie == null || string.IsNullOrEmpty(jwtCookie.Value))
            {
                filterContext.Result = new RedirectResult("~/User/UserLogin");
                return;
            }

            try
            {
                var principal = JwtTokenManager.ValidateToken(jwtCookie.Value);

                if (principal == null || !principal.Identity.IsAuthenticated)
                {
                    filterContext.Result = new RedirectResult("~/User/UserLogin");
                    return;
                }

                HttpContext.Current.User = principal;
                filterContext.HttpContext.User = principal;
            }
            catch (Exception)
            {
                filterContext.Result = new RedirectResult("~/User/UserLogin");
            }
        }
    }
}