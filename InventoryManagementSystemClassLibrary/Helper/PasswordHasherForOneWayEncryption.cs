
namespace InventoryManagementSystemClassLibrary.Helper
{
    public static class PasswordHasherForOneWayEncryption
    {
        private const int WorkFactor = 12;

        #region GenerateHashedPassword(string plainTextPassword)
        public static string GenerateHashedPassword(string plainTextPassword)
        {
            string salt = BCrypt.Net.BCrypt.GenerateSalt(WorkFactor);
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(plainTextPassword, salt);
            return hashedPassword;
        }
        #endregion

        #region IsPasswordValid(string inputPassword, string savedPasswordHash)
        public static bool IsPasswordValid(string inputPassword, string savedPasswordHash)
        {
            bool isMatch = BCrypt.Net.BCrypt.Verify(inputPassword, savedPasswordHash);
            return isMatch;
        }
        #endregion

    }
}
