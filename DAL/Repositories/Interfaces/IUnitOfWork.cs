using DAL.Entities;

namespace DAL.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Member>     Members     { get; }
        IGenericRepository<Trainer>    Trainers    { get; }
        IGenericRepository<HealthRecord> HealthRecords { get; }
        IGenericRepository<Plan>       Plans       { get; }
        IGenericRepository<Category>   Categories  { get; }
        IGenericRepository<Session>    Sessions    { get; }
        IGenericRepository<Membership> Memberships { get; }
        IGenericRepository<Booking>    Bookings    { get; }

        Task<int> SaveChangesAsync();
    }
}
