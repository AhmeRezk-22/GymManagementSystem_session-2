using DAL.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DAL.Data
{
    public class GymDbContext : IdentityDbContext<ApplicationUser>
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

        public DbSet<Member>      Members      { get; set; }
        public DbSet<Trainer>     Trainers     { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Plan>        Plans        { get; set; }
        public DbSet<Category>    Categories   { get; set; }
        public DbSet<Session>     Sessions     { get; set; }
        public DbSet<Membership>  Memberships  { get; set; }
        public DbSet<Booking>     Bookings     { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Member ────────────────────────────────────────────────────────
            modelBuilder.Entity<Member>(b =>
            {
                b.Property(m => m.Name).HasColumnType("varchar(50)").IsRequired();
                b.Property(m => m.Email).HasColumnType("varchar(100)").IsRequired();
                b.HasIndex(m => m.Email).IsUnique();
                b.Property(m => m.Phone).HasColumnType("varchar(11)").IsRequired();
                b.HasIndex(m => m.Phone).IsUnique();
                b.Property(m => m.Street).HasColumnType("varchar(30)");
                b.Property(m => m.City).HasColumnType("varchar(30)");
                b.Property(m => m.JoinDate).HasDefaultValueSql("GETDATE()");
            });

            // ── Trainer ───────────────────────────────────────────────────────
            modelBuilder.Entity<Trainer>(b =>
            {
                b.Property(t => t.Name).HasColumnType("varchar(50)").IsRequired();
                b.Property(t => t.Email).HasColumnType("varchar(100)").IsRequired();
                b.HasIndex(t => t.Email).IsUnique();
                b.Property(t => t.Phone).HasColumnType("varchar(11)").IsRequired();
                b.HasIndex(t => t.Phone).IsUnique();
                b.Property(t => t.Street).HasColumnType("varchar(30)");
                b.Property(t => t.City).HasColumnType("varchar(30)");
                b.Property(t => t.HireDate).HasDefaultValueSql("GETDATE()");
            });

            // ── Plan ──────────────────────────────────────────────────────────
            modelBuilder.Entity<Plan>(b =>
            {
                b.Property(p => p.Name).HasColumnType("varchar(50)").IsRequired();
                b.Property(p => p.Description).HasColumnType("varchar(200)").IsRequired();
                b.Property(p => p.Price).HasColumnType("decimal(10,2)");
                b.ToTable(tb => tb.HasCheckConstraint("CK_Plan_Duration",
                    "[DurationDays] BETWEEN 1 AND 365"));
            });

            // ── Category (seeded) ─────────────────────────────────────────────
            modelBuilder.Entity<Category>(b =>
            {
                b.Property(c => c.CategoryName).HasColumnType("varchar(20)").IsRequired();
                b.HasData(
                    new Category { Id = 1, CategoryName = "Cardio" },
                    new Category { Id = 2, CategoryName = "Strength" },
                    new Category { Id = 3, CategoryName = "Yoga" },
                    new Category { Id = 4, CategoryName = "Boxing" },
                    new Category { Id = 5, CategoryName = "CrossFit" }
                );
            });

            // ── Session ───────────────────────────────────────────────────────
            modelBuilder.Entity<Session>(b =>
            {
                b.ToTable(tb => tb.HasCheckConstraint("CK_Session_Capacity",
                    "[Capacity] BETWEEN 1 AND 25"));
            });

            // ── HealthRecord (1-1) ────────────────────────────────────────────
            modelBuilder.Entity<HealthRecord>(b =>
            {
                b.HasOne(h => h.Member)
                    .WithOne(m => m.HealthRecord)
                    .HasForeignKey<HealthRecord>(h => h.MemberId);
            });

            // ── Membership (composite PK) ─────────────────────────────────────
            modelBuilder.Entity<Membership>(b =>
            {
                b.HasKey(ms => new { ms.MemberId, ms.PlanId });
                b.Property(ms => ms.StartDate).HasDefaultValueSql("GETDATE()");
                b.HasOne(ms => ms.Member)
                    .WithMany(m => m.Memberships)
                    .HasForeignKey(ms => ms.MemberId);
                b.HasOne(ms => ms.Plan)
                    .WithMany(p => p.Memberships)
                    .HasForeignKey(ms => ms.PlanId);
                b.Ignore(ms => ms.Status);
            });

            // ── Booking (composite PK) ────────────────────────────────────────
            modelBuilder.Entity<Booking>(b =>
            {
                b.HasKey(bk => new { bk.MemberId, bk.SessionId });
                b.Property(bk => bk.BookingDate).HasDefaultValueSql("GETDATE()");
                b.HasOne(bk => bk.Member)
                    .WithMany(m => m.Bookings)
                    .HasForeignKey(bk => bk.MemberId);
                b.HasOne(bk => bk.Session)
                    .WithMany(s => s.Bookings)
                    .HasForeignKey(bk => bk.SessionId);
            });
        }
    }
}
