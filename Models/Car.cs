namespace Car_Rent_System_CynexBlazer.Models
{
    public class Car
    {
        public Guid Id { get; set; }

        public string Make { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int Year { get; set; }

        public string PlateNumber { get; set; } = string.Empty;

        public decimal DailyRate { get; set; }

        public Enums.CarStatus Status { get; set; } = Enums.CarStatus.Available;

        public Guid? OwnerId { get; set; }

        public VehicleOwner? Owner { get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
