using DAL.Enums;

namespace DAL.Entities
{
    public class HealthRecord
    {
        public int Id { get; set; }
        public double Height { get; set; }
        public double Weight { get; set; }
        public BloodType BloodType { get; set; }
        public string? Note { get; set; }
        public DateTime LastUpdate { get; set; }

        // FK
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
    }
}
