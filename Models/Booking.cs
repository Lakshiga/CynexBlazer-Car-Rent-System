namespace Car_Rent_System_CynexBlazer.Models
{
    public class Booking
    {
        public Guid Id { get; set; }

        public Guid CarId { get; set; }

        public Car? Car { get; set; }

        public Guid CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public Guid? DriverId { get; set; }

        public Driver? Driver { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal TotalAmount { get; set; }

        public Enums.BookingStatus Status { get; set; } = Enums.BookingStatus.Pending;

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
