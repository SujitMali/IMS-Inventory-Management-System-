
namespace InventoryManagementSystemClassLibrary.Model
{
    public class UserModel
    {
        public UserInfoModel UserInfo { get; set; } = new UserInfoModel();
        public UserCredentialModel UserCredentials { get; set; } = new UserCredentialModel();
    }
}
