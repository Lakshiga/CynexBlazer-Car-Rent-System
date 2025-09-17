namespace Car_Rent_System_CynexBlazer.Models
{
    public class Driver
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string LicenseNumber { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
