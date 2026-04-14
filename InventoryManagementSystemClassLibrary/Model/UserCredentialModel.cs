using System;

namespace InventoryManagementSystemClassLibrary.Model
{
    public class UserCredentialModel
    {
        public int UserCredentialid { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string PrimaryPassword { get; set; }
        public string SecondaryPassword { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedOn { get; set; }
    }
}
