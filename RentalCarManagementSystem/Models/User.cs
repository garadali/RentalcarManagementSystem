namespace RentalcarManagementSystem.Models
{
    public class User
    {
        internal bool Is_Available;

        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; } // Admin, Clerk
    }
}
