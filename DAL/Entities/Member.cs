namespace DAL.Entities
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public DateTime JoinDate { get; set; }

        // 1-1
        public HealthRecord? HealthRecord { get; set; }

        // M-M via Membership
        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();

        // M-M via Booking
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
