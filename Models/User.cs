namespace Car_Rent_System_CynexBlazer.Models
{
    public class User
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public Enums.Role Role { get; set; } = Enums.Role.Customer;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
