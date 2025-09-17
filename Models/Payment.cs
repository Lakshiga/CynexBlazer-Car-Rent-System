namespace Car_Rent_System_CynexBlazer.Models
{
    public class Payment
    {
        public Guid Id { get; set; }

        public Guid BookingId { get; set; }

        public Booking? Booking { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.UtcNow;

        public Enums.PaymentMethod Method { get; set; } = Enums.PaymentMethod.Cash;

        public Enums.PaymentStatus Status { get; set; } = Enums.PaymentStatus.Paid;
    }
}
