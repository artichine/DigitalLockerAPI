namespace DigitalLockerAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } // plain for now (easy)
        public string Role { get; set; } // User or Admin
    }
}
