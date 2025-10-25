namespace LibraryManager.Data
{
    public class Staff
    {
        public int StaffId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
    }
}
