using InventoryManagementSystemClassLibrary.DAL;
using InventoryManagementSystemClassLibrary.Model;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace InventoryManagementSystemClassLibrary.Helper
{
    public static class JwtTokenManager
    {
        private static readonly string secretKey = ConfigurationManager.AppSettings["JwtSecretKey"];

        public static string GenerateToken(UserInfoModel user, int expiryMinutes)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);

            var claims = new[]
            {
                   new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                   new Claim(ClaimTypes.GivenName, user.FirstName),
                   new Claim(ClaimTypes.Surname, user.LastName),
                   new Claim(ClaimTypes.Email, user.Email),
                   new Claim(ClaimTypes.MobilePhone, user.Mobile.ToString())
            };


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(expiryMinutes),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public static ClaimsPrincipal ValidateToken(string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token)) return null;

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(secretKey);

                var validationParams = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                SecurityToken validatedToken;
                return tokenHandler.ValidateToken(token, validationParams, out validatedToken);
            }
            catch (Exception ex)
            {
                Errors.LogErrorToDb(ex, 1);
                Errors.LogErrorToFile(ex);
                return null;
            }
        }
    }
}
